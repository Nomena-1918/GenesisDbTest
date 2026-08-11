namespace GenesisDb.Utils;

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.Data.SqlClient;


public class ConstraintDisabler
{
  public enum DbType { PostgreSQL, MySQL, SQLServer, Oracle }

  private readonly DbConnection _connection;
  private readonly DbType _dbType;
  private readonly Stack<string> _restoreDdls = new Stack<string>();
  private readonly HashSet<string> _processedTables = new HashSet<string>();

  public ConstraintDisabler(DbConnection connection)
  {
    _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    _dbType = DetectDatabaseType();
  }

  private DbType DetectDatabaseType()
  {
    switch (_connection)
    {
      
      case SqlConnection:
          return DbType.SQLServer;
      
        default:
          throw new NotSupportedException($"SGBD non pris en charge: {_connection.GetType().Name}");
    }
  }

  public void StartTransaction()
  {
      if (_dbType == DbType.PostgreSQL)
      {
          using var cmd = _connection.CreateCommand();
          cmd.CommandText = "SET CONSTRAINTS ALL DEFERRED";
          cmd.ExecuteNonQuery();
    }
  }

  public void DisableConstraintsForTable(string tableName)
  {
    if (_processedTables.Contains(tableName)) return;
    _processedTables.Add(tableName);

    switch (_dbType)
    {
      
      case DbType.SQLServer:
        DisableSqlServer(tableName);
        break;
      
    }
  }

  public void RestoreConstraints()
  {
    Console.WriteLine($"Restoring {_restoreDdls.Count} constraints");

    // Separate NOT NULL and other constraints to restore NOT NULL first
    var notNullDdls = new List<string>();
    var otherDdls = new List<string>();
    foreach (var ddl in _restoreDdls)
    {
      if (ddl.Contains("NOT NULL"))
      notNullDdls.Add(ddl);
      else
      otherDdls.Add(ddl);
    }

    // Restore NOT NULL constraints first
    foreach (var ddl in notNullDdls)
    {
      try
      {
        Console.WriteLine($"Restoring: {ddl}");
            using (var cmd = CreateDbCommand(ddl))
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine($"Successfully restored: {ddl}");
            }
        }
        catch (DbException ex)
        {
            Console.Error.WriteLine($"Error restoring constraint: {ddl}");
            Console.Error.WriteLine($"Reason: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.Error.WriteLine($"Connection issue: {ex.Message}");
        }
    }

    // Restore other constraints (CHECK, FOREIGN KEY, UNIQUE)
    foreach (var ddl in otherDdls)
    {
        try
        {
            Console.WriteLine($"Restoring: {ddl}");
            using (var cmd = CreateDbCommand(ddl))
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine($"Successfully restored: {ddl}");
            }
        }
        catch (DbException ex)
        {
            Console.Error.WriteLine($"Error restoring constraint: {ddl}");
            Console.Error.WriteLine($"Reason: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.Error.WriteLine($"Connection issue: {ex.Message}");
        }
    }

    _restoreDdls.Clear();
    _processedTables.Clear();
}

  private DbCommand CreateDbCommand(string commandText)
  {
      switch (_dbType)
      {
          
          case DbType.SQLServer:
              return new SqlCommand(commandText, (SqlConnection)_connection);
          
          default:
              throw new NotSupportedException($"Unsupported database type: {_dbType}");
      }
  }
  
  private void DisableSqlServer(string tableName)
  {
    if (string.IsNullOrWhiteSpace(tableName))
    {
      Console.Error.WriteLine("Table name cannot be null or empty");
      throw new ArgumentException("Table name cannot be null or empty");
    }

    // Sanitize table name
    if (!tableName.All(c => char.IsLetterOrDigit(c) || c == '_'))
    {
      Console.Error.WriteLine($"Invalid table name: {tableName}");
      throw new ArgumentException("Invalid table name");
    }

    // Get schema (default to dbo)
    string schema = "dbo";

    string qualifiedTableName = $"[{schema}].[{tableName}]";

    try
    {
      // Begin transaction
      using (var cmd = new SqlCommand("BEGIN TRANSACTION"))
      {
        cmd.ExecuteNonQuery();
      }

      // 1. UNIQUE Constraints
      using (var cmd = new SqlCommand(
        "SELECT i.name AS constraint_name, " +
        "STRING_AGG(COL_NAME(ic.object_id, ic.column_id), ',') AS columns " +
        "FROM sys.indexes i " +
        "JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id " +
        "JOIN sys.tables t ON i.object_id = t.object_id " +
        "JOIN sys.schemas s ON t.schema_id = s.schema_id " +
        "WHERE i.is_unique = 1 AND i.is_primary_key = 0 " +
        "AND t.name = @tableName AND s.name = @schema " +
        "GROUP BY i.name"))
      {
        cmd.Parameters.AddWithValue("@tableName", tableName);
        cmd.Parameters.AddWithValue("@schema", schema);
        using (var reader = cmd.ExecuteReader())
        {
          while (reader.Read())
          {
            string name = reader["constraint_name"]?.ToString();
            string columns = reader["columns"]?.ToString();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(columns))
            {
              Console.WriteLine($"Skipping invalid UNIQUE constraint for table {schema}.{tableName}: name={name}, columns={columns}");
              continue;
            }

            string restoreSQL = $"ALTER TABLE {qualifiedTableName} ADD CONSTRAINT [{name}] UNIQUE ([{columns.Replace(",", "],[")}])";
            _restoreDdls.Push(restoreSQL);
            using (var dropCmd = CreateDbCommand($"ALTER TABLE {qualifiedTableName} DROP CONSTRAINT [{name}]"))
            {
              dropCmd.ExecuteNonQuery();
              Console.WriteLine($"Dropped UNIQUE constraint [{name}] on table {schema}.{tableName}");
            }
          }
        }
      }

      // 2. CHECK Constraints
      using (var cmd = new SqlCommand(
        "SELECT cc.name AS name, cc.definition AS def " +
        "FROM sys.check_constraints cc " +
        "JOIN sys.objects t ON cc.parent_object_id = t.object_id " +
        "JOIN sys.schemas s ON t.schema_id = s.schema_id " +
        "WHERE t.name = @tableName AND s.name = @schema"))
      {
        cmd.Parameters.AddWithValue("@tableName", tableName);
        cmd.Parameters.AddWithValue("@schema", schema);
        using (var reader = cmd.ExecuteReader())
        {
          while (reader.Read())
          {
            string name = reader["name"]?.ToString();
            string def = reader["def"]?.ToString();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(def))
            {
              Console.WriteLine($"Skipping invalid CHECK constraint for table {schema}.{tableName}: name={name}, def={def}");
                  continue;
              }

              string restoreSQL = $"ALTER TABLE {qualifiedTableName} ADD CONSTRAINT [{name}] CHECK ({def})";
              _restoreDdls.Push(restoreSQL);
              using (var dropCmd = CreateDbCommand($"ALTER TABLE {qualifiedTableName} DROP CONSTRAINT [{name}]"))
              {
                  dropCmd.ExecuteNonQuery();
                  Console.WriteLine($"Dropped CHECK constraint [{name}] on table {schema}.{tableName}");
              }
          }
        }
      }

      // 3. FOREIGN KEY Constraints
      using (var cmd = new SqlCommand(
        "SELECT fk.name AS name, " +
        "COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS col, " +
        "OBJECT_NAME(fk.referenced_object_id) AS refTable, " +
        "COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS refCol " +
        "FROM sys.foreign_keys fk " +
        "JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id " +
        "JOIN sys.tables t ON fk.parent_object_id = t.object_id " +
        "JOIN sys.schemas s ON t.schema_id = s.schema_id " +
        "WHERE t.name = @tableName AND s.name = @schema"))
      {
        cmd.Parameters.AddWithValue("@tableName", tableName);
        cmd.Parameters.AddWithValue("@schema", schema);
        using (var reader = cmd.ExecuteReader())
        {
          while (reader.Read())
          {
            string name = reader["name"]?.ToString();
            string col = reader["col"]?.ToString();
            string refTable = reader["refTable"]?.ToString();
            string refCol = reader["refCol"]?.ToString();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(col) || string.IsNullOrEmpty(refTable) || string.IsNullOrEmpty(refCol))
            {
              Console.WriteLine($"Skipping invalid FOREIGN KEY constraint for table {schema}.{tableName}: name={name}, col={col}, refTable={refTable}, refCol={refCol}");
              continue;
            }

            string restoreSQL = $"ALTER TABLE {qualifiedTableName} ADD CONSTRAINT [{name}] FOREIGN KEY ([{col}]) REFERENCES [{refTable}]([{refCol}])";
            _restoreDdls.Push(restoreSQL);
            using (var dropCmd = CreateDbCommand($"ALTER TABLE {qualifiedTableName} DROP CONSTRAINT [{name}]"))
            {
                dropCmd.ExecuteNonQuery();
                Console.WriteLine($"Dropped FOREIGN KEY constraint [{name}] on table {schema}.{tableName}");
            }
          }
        }
      }

      // 4. NOT NULL Constraints (excluding IDENTITY columns)
      using (var cmd = new SqlCommand(
        "SELECT c.name, t.name AS type_name, " +
        "CASE " +
        "  WHEN t.name IN ('decimal', 'numeric') THEN t.name + '(' + CAST(c.precision AS VARCHAR) + ',' + CAST(c.scale AS VARCHAR) + ')' " +
        "  WHEN t.name IN ('varchar', 'nvarchar', 'char', 'nchar') THEN t.name + '(' + CASE WHEN c.max_length = -1 THEN 'MAX' ELSE CAST(c.max_length AS VARCHAR) END + ')' " +
        "  ELSE t.name " +
        "END AS def " +
        "FROM sys.columns c " +
        "JOIN sys.types t ON c.system_type_id = t.system_type_id " +
        "WHERE c.object_id = OBJECT_ID(@qualifiedTableName) AND c.is_nullable = 0 AND c.is_identity = 0"))
      {
        cmd.Parameters.AddWithValue("@qualifiedTableName", $"{schema}.{tableName}");
        using (var reader = cmd.ExecuteReader())
        {
          while (reader.Read())
          {
            string colName = reader["name"]?.ToString();
            string def = reader["def"]?.ToString();
            if (string.IsNullOrEmpty(colName) || string.IsNullOrEmpty(def))
            {
              Console.WriteLine($"Skipping invalid NOT NULL column for table {schema}.{tableName}: name={colName}, def={def}");
            continue;
            }

            string restoreSQL = $"ALTER TABLE {qualifiedTableName} ALTER COLUMN [{colName}] {def} NOT NULL";
            _restoreDdls.Push(restoreSQL);
            using (var dropCmd = CreateDbCommand($"ALTER TABLE {qualifiedTableName} ALTER COLUMN [{colName}] {def} NULL"))
            {
              dropCmd.ExecuteNonQuery();
              Console.WriteLine($"Dropped NOT NULL constraint on column [{colName}] in table {schema}.{tableName}");
            }
          }
        }
      }

      // Commit transaction
      using (var cmd = new SqlCommand("COMMIT TRANSACTION"))
      {
        cmd.ExecuteNonQuery();
      }
    }
    catch (DbException ex)
    {
      // Rollback transaction on error
      try
      {
        using (var cmd = new SqlCommand("ROLLBACK TRANSACTION"))
        {
          cmd.ExecuteNonQuery();
        }
      }
      catch (DbException rollbackEx)
      {
        Console.Error.WriteLine($"Failed to rollback transaction for table {schema}.{tableName}: {rollbackEx.Message}");
      }
      throw;
    }
  }
  
}

namespace GenesisDb.Models.Dto;

using System.Text.Json.Serialization;

public class CategorieDto
{
	public int? Id { get; set; }

	public string? NomCategorie { get; set; }

	public string? Description { get; set; }
	

  public Categorie ToEntity() => new()
  {
    	NomCategorie = NomCategorie,
    	Description = Description
    	
  };

  public Categorie ToEntity(int id) => new()
  {
    	Id = id
    ,
    	NomCategorie = NomCategorie,
    	Description = Description
    	
  };
}

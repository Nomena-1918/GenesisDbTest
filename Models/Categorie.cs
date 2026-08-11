namespace GenesisDb.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

[Table("CATEGORIE")]
public class Categorie  
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	[Column("id")]
	public int Id { get; set; }


	[Column("nom_categorie")]
	[StringLength(50)]
	public string? NomCategorie { get; set; }

	[Column("description")]
	[StringLength(2147483647)]
	public string? Description { get; set; }
	

}

namespace GenesisDb.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

[Table("PERSONNE")]
public class Personne  
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	[Column("id")]
	public int Id { get; set; }


	[Column("nom")]
	[StringLength(50)]
	public string? Nom { get; set; }

	[Column("prenom")]
	[StringLength(50)]
	public string? Prenom { get; set; }

	[Column("date_naissance")]
	public DateOnly? DateNaissance { get; set; }

	[Column("biographie")]
	[StringLength(2147483647)]
	public string? Biographie { get; set; }

	[Column("numero_ss")]
	public long? NumeroSs { get; set; }

	[Column("isRetired")]
	public Boolean? Isretired { get; set; }
	

}

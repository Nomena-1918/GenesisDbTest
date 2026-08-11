namespace GenesisDb.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

[Table("vue_personnes_passeports")]
public class VuePersonnesPasseport  
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	[Column("id_personne")]
	public int IdPersonne { get; set; }


	[Column("nom")]
	[StringLength(50)]
	public string? Nom { get; set; }

	[Column("prenom")]
	[StringLength(50)]
	public string? Prenom { get; set; }

	[Column("date_naissance")]
	public DateOnly? DateNaissance { get; set; }

	[Column("numero_ss")]
	public long? NumeroSs { get; set; }

	[Column("isRetired")]
	public Boolean? Isretired { get; set; }

	[Column("numero_passeport")]
	[StringLength(20)]
	public string? NumeroPasseport { get; set; }

	[Column("date_expiration")]
	public DateOnly? DateExpiration { get; set; }
	

}

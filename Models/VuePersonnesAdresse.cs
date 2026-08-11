namespace GenesisDb.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

[Table("vue_personnes_adresses")]
public class VuePersonnesAdresse  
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

	[Column("id_adresse")]
	public int? IdAdresse { get; set; }

	[Column("rue")]
	[StringLength(100)]
	public string? Rue { get; set; }

	[Column("ville")]
	[StringLength(50)]
	public string? Ville { get; set; }

	[Column("code_postal")]
	[StringLength(10)]
	public string? CodePostal { get; set; }

	[Column("latitude")]
	public double? Latitude { get; set; }
	

}

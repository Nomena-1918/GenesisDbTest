namespace GenesisDb.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

[Table("vue_participation_projets")]
public class VueParticipationProjet  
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

	[Column("id_projet")]
	[Required(ErrorMessage = "IdProjet cannot be null")]
	public int? IdProjet { get; set; }

	[Column("nom_projet")]
	[StringLength(100)]
	public string? NomProjet { get; set; }

	[Column("date_debut")]
	public DateOnly? DateDebut { get; set; }

	[Column("budget_estime")]
	public double? BudgetEstime { get; set; }

	[Column("role_dans_projet")]
	[StringLength(50)]
	public string? RoleDansProjet { get; set; }

	[Column("date_inscription")]
	public DateTime? DateInscription { get; set; }
	

}

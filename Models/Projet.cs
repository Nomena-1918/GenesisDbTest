namespace GenesisDb.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

[Table("PROJET")]
public class Projet  
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	[Column("id")]
	public int Id { get; set; }


	[Column("nom_projet")]
	[StringLength(100)]
	public string? NomProjet { get; set; }

	[Column("date_debut")]
	public DateOnly? DateDebut { get; set; }

	[Column("budget_estime")]
	public double? BudgetEstime { get; set; }
	

}

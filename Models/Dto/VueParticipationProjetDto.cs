namespace GenesisDb.Models.Dto;

using System.Text.Json.Serialization;

public class VueParticipationProjetDto
{
	public int? IdPersonne { get; set; }

	public string? Nom { get; set; }

	public string? Prenom { get; set; }

	public int? IdProjet { get; set; }
	public int? IdProjetMin { get; set; }
	public int? IdProjetMax { get; set; }
	

	public string? NomProjet { get; set; }

	public DateOnly? DateDebut { get; set; }
	public DateOnly? DateDebutMin { get; set; }
	public DateOnly? DateDebutMax { get; set; }
	

	public double? BudgetEstime { get; set; }
	public double? BudgetEstimeMin { get; set; }
	public double? BudgetEstimeMax { get; set; }
	

	public string? RoleDansProjet { get; set; }

	public DateTime? DateInscription { get; set; }
	public DateTime? DateInscriptionMin { get; set; }
	public DateTime? DateInscriptionMax { get; set; }
	
	

  public VueParticipationProjet ToEntity() => new()
  {
    	Nom = Nom,
    	Prenom = Prenom,
    	IdProjet = IdProjet,
    	NomProjet = NomProjet,
    	DateDebut = DateDebut,
    	BudgetEstime = BudgetEstime,
    	RoleDansProjet = RoleDansProjet,
    	DateInscription = DateInscription
    	
  };

  public VueParticipationProjet ToEntity(int id) => new()
  {
    	IdPersonne = id
    ,
    	Nom = Nom,
    	Prenom = Prenom,
    	IdProjet = IdProjet,
    	NomProjet = NomProjet,
    	DateDebut = DateDebut,
    	BudgetEstime = BudgetEstime,
    	RoleDansProjet = RoleDansProjet,
    	DateInscription = DateInscription
    	
  };
}

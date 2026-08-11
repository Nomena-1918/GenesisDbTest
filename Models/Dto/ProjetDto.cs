namespace GenesisDb.Models.Dto;

using System.Text.Json.Serialization;

public class ProjetDto
{
	public int? Id { get; set; }

	public string? NomProjet { get; set; }

	public DateOnly? DateDebut { get; set; }
	public DateOnly? DateDebutMin { get; set; }
	public DateOnly? DateDebutMax { get; set; }
	

	public double? BudgetEstime { get; set; }
	public double? BudgetEstimeMin { get; set; }
	public double? BudgetEstimeMax { get; set; }
	
	

  public Projet ToEntity() => new()
  {
    	NomProjet = NomProjet,
    	DateDebut = DateDebut,
    	BudgetEstime = BudgetEstime
    	
  };

  public Projet ToEntity(int id) => new()
  {
    	Id = id
    ,
    	NomProjet = NomProjet,
    	DateDebut = DateDebut,
    	BudgetEstime = BudgetEstime
    	
  };
}

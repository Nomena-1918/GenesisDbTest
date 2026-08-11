namespace GenesisDb.Models.Dto;

using System.Text.Json.Serialization;

public class PersonneDto
{
	public int? Id { get; set; }

	public string? Nom { get; set; }

	public string? Prenom { get; set; }

	public DateOnly? DateNaissance { get; set; }
	public DateOnly? DateNaissanceMin { get; set; }
	public DateOnly? DateNaissanceMax { get; set; }
	

	public string? Biographie { get; set; }

	public long? NumeroSs { get; set; }
	public long? NumeroSsMin { get; set; }
	public long? NumeroSsMax { get; set; }
	

	public Boolean? Isretired { get; set; }
	

  public Personne ToEntity() => new()
  {
    	Nom = Nom,
    	Prenom = Prenom,
    	DateNaissance = DateNaissance,
    	Biographie = Biographie,
    	NumeroSs = NumeroSs,
    	Isretired = Isretired
    	
  };

  public Personne ToEntity(int id) => new()
  {
    	Id = id
    ,
    	Nom = Nom,
    	Prenom = Prenom,
    	DateNaissance = DateNaissance,
    	Biographie = Biographie,
    	NumeroSs = NumeroSs,
    	Isretired = Isretired
    	
  };
}

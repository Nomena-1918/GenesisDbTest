namespace GenesisDb.Models.Dto;

using System.Text.Json.Serialization;

public class VuePersonnesPasseportDto
{
	public int? IdPersonne { get; set; }

	public string? Nom { get; set; }

	public string? Prenom { get; set; }

	public DateOnly? DateNaissance { get; set; }
	public DateOnly? DateNaissanceMin { get; set; }
	public DateOnly? DateNaissanceMax { get; set; }
	

	public long? NumeroSs { get; set; }
	public long? NumeroSsMin { get; set; }
	public long? NumeroSsMax { get; set; }
	

	public Boolean? Isretired { get; set; }

	public string? NumeroPasseport { get; set; }

	public DateOnly? DateExpiration { get; set; }
	public DateOnly? DateExpirationMin { get; set; }
	public DateOnly? DateExpirationMax { get; set; }
	
	

  public VuePersonnesPasseport ToEntity() => new()
  {
    	Nom = Nom,
    	Prenom = Prenom,
    	DateNaissance = DateNaissance,
    	NumeroSs = NumeroSs,
    	Isretired = Isretired,
    	NumeroPasseport = NumeroPasseport,
    	DateExpiration = DateExpiration
    	
  };

  public VuePersonnesPasseport ToEntity(int id) => new()
  {
    	IdPersonne = id
    ,
    	Nom = Nom,
    	Prenom = Prenom,
    	DateNaissance = DateNaissance,
    	NumeroSs = NumeroSs,
    	Isretired = Isretired,
    	NumeroPasseport = NumeroPasseport,
    	DateExpiration = DateExpiration
    	
  };
}

namespace GenesisDb.Models.Dto;

using System.Text.Json.Serialization;

public class VuePersonnesAdresseDto
{
	public int? IdPersonne { get; set; }

	public string? Nom { get; set; }

	public string? Prenom { get; set; }

	public int? IdAdresse { get; set; }
	public int? IdAdresseMin { get; set; }
	public int? IdAdresseMax { get; set; }
	

	public string? Rue { get; set; }

	public string? Ville { get; set; }

	public string? CodePostal { get; set; }

	public double? Latitude { get; set; }
	public double? LatitudeMin { get; set; }
	public double? LatitudeMax { get; set; }
	
	

  public VuePersonnesAdresse ToEntity() => new()
  {
    	Nom = Nom,
    	Prenom = Prenom,
    	IdAdresse = IdAdresse,
    	Rue = Rue,
    	Ville = Ville,
    	CodePostal = CodePostal,
    	Latitude = Latitude
    	
  };

  public VuePersonnesAdresse ToEntity(int id) => new()
  {
    	IdPersonne = id
    ,
    	Nom = Nom,
    	Prenom = Prenom,
    	IdAdresse = IdAdresse,
    	Rue = Rue,
    	Ville = Ville,
    	CodePostal = CodePostal,
    	Latitude = Latitude
    	
  };
}

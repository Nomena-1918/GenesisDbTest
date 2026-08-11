namespace GenesisDb.Models.Dto;

using System.Text.Json.Serialization;

public class PasseportDto
{
	public int? Id { get; set; }

	public string? Numero { get; set; }

	public DateOnly? DateExpiration { get; set; }
	public DateOnly? DateExpirationMin { get; set; }
	public DateOnly? DateExpirationMax { get; set; }
	

	public int? IdPersonne { get; set; }
	public PersonneDto? IdpersonnePersonne { get; set; }

	

  public Passeport ToEntity() => new()
  {
    	Numero = Numero,
    	DateExpiration = DateExpiration,
    	IdPersonne = IdpersonnePersonne?.Id
    	
    	
  };

  public Passeport ToEntity(int id) => new()
  {
    	Id = id
    ,
    	Numero = Numero,
    	DateExpiration = DateExpiration,
    	IdPersonne = IdpersonnePersonne?.Id
    	
    	
  };
}

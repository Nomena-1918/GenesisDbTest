namespace GenesisDb.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

[Table("PASSEPORT")]
public class Passeport  
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	[Column("id")]
	public int Id { get; set; }


	[Column("numero")]
	[StringLength(20)]
	public string? Numero { get; set; }

	[Column("date_expiration")]
	public DateOnly? DateExpiration { get; set; }

	[Column("id_personne")]
	public int? IdPersonne { get; set; }
	[ForeignKey(nameof(IdPersonne))]
	public virtual Personne? IdpersonnePersonne { get; set; }

	

}

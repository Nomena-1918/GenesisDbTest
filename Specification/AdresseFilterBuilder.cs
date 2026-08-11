namespace GenesisDb.Specification;

using System.Linq.Expressions;
using GenesisDb.Models;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

public sealed class AdresseFilterBuilder : FilterBuilder<Adresse, AdresseDto>
{
    public override AdresseFilterBuilder Build(AdresseDto dto)
    {
    	AddEquals(e => e.Id, dto.Id);

    	AddLike(e => e.Rue, dto.Rue);
    	

    	AddLike(e => e.Ville, dto.Ville);
    	

    	AddLike(e => e.CodePostal, dto.CodePostal);
    	

    	AddEquals(e => e.IdPersonne, dto.IdPersonne);  
    	if (dto.IdpersonnePersonne is { } idpersonnePersonne)
            	AddEquals(e => e.IdPersonne, idpersonnePersonne.Id);
    

    	AddRange(e => e.Latitude,  dto.LatitudeMin,  dto.LatitudeMax);
    	AddEquals(e => e.Latitude, dto.Latitude);
    
    	
        return this;
    }
}

namespace GenesisDb.Specification;

using System.Linq.Expressions;
using GenesisDb.Models;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

public sealed class VuePersonnesAdresseFilterBuilder : FilterBuilder<VuePersonnesAdresse, VuePersonnesAdresseDto>
{
    public override VuePersonnesAdresseFilterBuilder Build(VuePersonnesAdresseDto dto)
    {
    	AddEquals(e => e.IdPersonne, dto.IdPersonne);

    	AddLike(e => e.Nom, dto.Nom);
    	

    	AddLike(e => e.Prenom, dto.Prenom);
    	

    	AddRange(e => e.IdAdresse,  dto.IdAdresseMin,  dto.IdAdresseMax);
    	AddEquals(e => e.IdAdresse, dto.IdAdresse);
    

    	AddLike(e => e.Rue, dto.Rue);
    	

    	AddLike(e => e.Ville, dto.Ville);
    	

    	AddLike(e => e.CodePostal, dto.CodePostal);
    	

    	AddRange(e => e.Latitude,  dto.LatitudeMin,  dto.LatitudeMax);
    	AddEquals(e => e.Latitude, dto.Latitude);
    
    	
        return this;
    }
}

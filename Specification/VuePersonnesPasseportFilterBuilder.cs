namespace GenesisDb.Specification;

using System.Linq.Expressions;
using GenesisDb.Models;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

public sealed class VuePersonnesPasseportFilterBuilder : FilterBuilder<VuePersonnesPasseport, VuePersonnesPasseportDto>
{
    public override VuePersonnesPasseportFilterBuilder Build(VuePersonnesPasseportDto dto)
    {
    	AddEquals(e => e.IdPersonne, dto.IdPersonne);

    	AddLike(e => e.Nom, dto.Nom);
    	

    	AddLike(e => e.Prenom, dto.Prenom);
    	

    	AddRange(e => e.DateNaissance,  dto.DateNaissanceMin,  dto.DateNaissanceMax);
    	AddEquals(e => e.DateNaissance, dto.DateNaissance);
    

    	AddRange(e => e.NumeroSs,  dto.NumeroSsMin,  dto.NumeroSsMax);
    	AddEquals(e => e.NumeroSs, dto.NumeroSs);
    

    	AddEquals(e => e.Isretired, dto.Isretired);

    	AddLike(e => e.NumeroPasseport, dto.NumeroPasseport);
    	

    	AddRange(e => e.DateExpiration,  dto.DateExpirationMin,  dto.DateExpirationMax);
    	AddEquals(e => e.DateExpiration, dto.DateExpiration);
    
    	
        return this;
    }
}

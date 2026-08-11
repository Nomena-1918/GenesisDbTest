namespace GenesisDb.Specification;

using System.Linq.Expressions;
using GenesisDb.Models;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

public sealed class PersonneFilterBuilder : FilterBuilder<Personne, PersonneDto>
{
    public override PersonneFilterBuilder Build(PersonneDto dto)
    {
    	AddEquals(e => e.Id, dto.Id);

    	AddLike(e => e.Nom, dto.Nom);
    	

    	AddLike(e => e.Prenom, dto.Prenom);
    	

    	AddRange(e => e.DateNaissance,  dto.DateNaissanceMin,  dto.DateNaissanceMax);
    	AddEquals(e => e.DateNaissance, dto.DateNaissance);
    

    	AddLike(e => e.Biographie, dto.Biographie);
    	

    	AddRange(e => e.NumeroSs,  dto.NumeroSsMin,  dto.NumeroSsMax);
    	AddEquals(e => e.NumeroSs, dto.NumeroSs);
    

    	AddEquals(e => e.Isretired, dto.Isretired);
    	
        return this;
    }
}

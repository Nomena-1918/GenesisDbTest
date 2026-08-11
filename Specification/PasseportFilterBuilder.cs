namespace GenesisDb.Specification;

using System.Linq.Expressions;
using GenesisDb.Models;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

public sealed class PasseportFilterBuilder : FilterBuilder<Passeport, PasseportDto>
{
    public override PasseportFilterBuilder Build(PasseportDto dto)
    {
    	AddEquals(e => e.Id, dto.Id);

    	AddLike(e => e.Numero, dto.Numero);
    	

    	AddRange(e => e.DateExpiration,  dto.DateExpirationMin,  dto.DateExpirationMax);
    	AddEquals(e => e.DateExpiration, dto.DateExpiration);
    

    	AddEquals(e => e.IdPersonne, dto.IdPersonne);  
    	if (dto.IdpersonnePersonne is { } idpersonnePersonne)
            	AddEquals(e => e.IdPersonne, idpersonnePersonne.Id);
    
    	
        return this;
    }
}

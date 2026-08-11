namespace GenesisDb.Specification;

using System.Linq.Expressions;
using GenesisDb.Models;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

public sealed class CategorieFilterBuilder : FilterBuilder<Categorie, CategorieDto>
{
    public override CategorieFilterBuilder Build(CategorieDto dto)
    {
    	AddEquals(e => e.Id, dto.Id);

    	AddLike(e => e.NomCategorie, dto.NomCategorie);
    	

    	AddLike(e => e.Description, dto.Description);
    	
    	
        return this;
    }
}

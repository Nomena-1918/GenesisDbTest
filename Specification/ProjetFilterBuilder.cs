namespace GenesisDb.Specification;

using System.Linq.Expressions;
using GenesisDb.Models;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

public sealed class ProjetFilterBuilder : FilterBuilder<Projet, ProjetDto>
{
    public override ProjetFilterBuilder Build(ProjetDto dto)
    {
    	AddEquals(e => e.Id, dto.Id);

    	AddLike(e => e.NomProjet, dto.NomProjet);
    	

    	AddRange(e => e.DateDebut,  dto.DateDebutMin,  dto.DateDebutMax);
    	AddEquals(e => e.DateDebut, dto.DateDebut);
    

    	AddRange(e => e.BudgetEstime,  dto.BudgetEstimeMin,  dto.BudgetEstimeMax);
    	AddEquals(e => e.BudgetEstime, dto.BudgetEstime);
    
    	
        return this;
    }
}

namespace GenesisDb.Specification;

using System.Linq.Expressions;
using GenesisDb.Models;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

public sealed class VueParticipationProjetFilterBuilder : FilterBuilder<VueParticipationProjet, VueParticipationProjetDto>
{
    public override VueParticipationProjetFilterBuilder Build(VueParticipationProjetDto dto)
    {
    	AddEquals(e => e.IdPersonne, dto.IdPersonne);

    	AddLike(e => e.Nom, dto.Nom);
    	

    	AddLike(e => e.Prenom, dto.Prenom);
    	

    	AddRange(e => e.IdProjet,  dto.IdProjetMin,  dto.IdProjetMax);
    	AddEquals(e => e.IdProjet, dto.IdProjet);
    

    	AddLike(e => e.NomProjet, dto.NomProjet);
    	

    	AddRange(e => e.DateDebut,  dto.DateDebutMin,  dto.DateDebutMax);
    	AddEquals(e => e.DateDebut, dto.DateDebut);
    

    	AddRange(e => e.BudgetEstime,  dto.BudgetEstimeMin,  dto.BudgetEstimeMax);
    	AddEquals(e => e.BudgetEstime, dto.BudgetEstime);
    

    	AddLike(e => e.RoleDansProjet, dto.RoleDansProjet);
    	

    	AddRange(e => e.DateInscription,  dto.DateInscriptionMin,  dto.DateInscriptionMax);
    	AddEquals(e => e.DateInscription, dto.DateInscription);
    
    	
        return this;
    }
}

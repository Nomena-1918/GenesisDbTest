using System.Collections.Generic;
using System.Linq.Expressions;
using GenesisDb.Exceptions;
using GenesisDb.Models;
using GenesisDb.Repositories.Interface;
using GenesisDb.Repositories.Implementation;
using GenesisDb.Services.Interface;
using GenesisDb.Services.Generic;
using GenesisDb.Specification;
using GenesisDb.Models.Dto;
using GenesisDb.Utils;

namespace GenesisDb.Services.Implementation;

public class VueParticipationProjetService : BaseService<VueParticipationProjet, int, VueParticipationProjetDto>, IVueParticipationProjetService
{
    private readonly IVueParticipationProjetRepository _repository;

    public VueParticipationProjetService(IVueParticipationProjetRepository repository)
    {
        _repository = repository;
    }

    public override async Task<PagedResponse<VueParticipationProjet>> GetAllAsync(
        int page, int pageSize, string? sorting,
        params Expression<Func<VueParticipationProjet, object?>>[]? includes)
    {
        try
        {
            return await _repository.SearchAsync(
                _ => true, page, pageSize, sorting, includes);
        }
        catch (Exception ex)
        {
            throw new InternalServerErrorException("Error while retrieving all vue participation projet", ex);
        }
    }

    public override async Task<PagedResponse<VueParticipationProjet>> SearchAsync(
        VueParticipationProjetDto searchDto,
        int page, int pageSize, string? sorting)
    {
        try
        {
            var predicate = new VueParticipationProjetFilterBuilder().Build(searchDto).Combine();
            return await _repository.SearchAsync(predicate, page, pageSize, sorting );
        }
        catch (Exception ex)
        {
            throw new InternalServerErrorException("Error while searching vue participation projet", ex);
        }
    }  

    public override async Task<VueParticipationProjet?> GetByIdAsync(int id, params Expression<Func<VueParticipationProjet, object?>>[]? includeProperties)
    {
        try
        {
          return await _repository.GetByIdAsync(id, includeProperties);
        }
        catch (Exception ex)
        {
          throw new ResourceNotFoundException("VueParticipationProjet not found with idPersonne : " + id);
        }
    }
    
    public override async Task AddAsync(VueParticipationProjet vueParticipationProjet)
    {
        throw new NotSupportedException("Operation not supported for view-based entity.");
    }
    

    
    public override async Task UpdateAsync(VueParticipationProjet vueParticipationProjet)
    {
        throw new NotSupportedException("Operation not supported for view-based entity.");
    }
    

    
    public override async Task DeleteAsync(int id)
    {
        throw new NotSupportedException("Operation not supported for view-based entity.");
    }
    

    public override async Task<bool> ExistsAsync(int id)
    {
      try 
      {
        return await _repository.ExistsAsync(id);
      }
      catch (Exception ex)
      {
        throw new InternalServerErrorException("Error while checking the existence of vue participation projet", ex);
      }
    }
}

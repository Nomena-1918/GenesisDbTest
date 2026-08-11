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

public class VuePersonnesPasseportService : BaseService<VuePersonnesPasseport, int, VuePersonnesPasseportDto>, IVuePersonnesPasseportService
{
    private readonly IVuePersonnesPasseportRepository _repository;

    public VuePersonnesPasseportService(IVuePersonnesPasseportRepository repository)
    {
        _repository = repository;
    }

    public override async Task<PagedResponse<VuePersonnesPasseport>> GetAllAsync(
        int page, int pageSize, string? sorting,
        params Expression<Func<VuePersonnesPasseport, object?>>[]? includes)
    {
        try
        {
            return await _repository.SearchAsync(
                _ => true, page, pageSize, sorting, includes);
        }
        catch (Exception ex)
        {
            throw new InternalServerErrorException("Error while retrieving all vue personnes passeport", ex);
        }
    }

    public override async Task<PagedResponse<VuePersonnesPasseport>> SearchAsync(
        VuePersonnesPasseportDto searchDto,
        int page, int pageSize, string? sorting)
    {
        try
        {
            var predicate = new VuePersonnesPasseportFilterBuilder().Build(searchDto).Combine();
            return await _repository.SearchAsync(predicate, page, pageSize, sorting );
        }
        catch (Exception ex)
        {
            throw new InternalServerErrorException("Error while searching vue personnes passeport", ex);
        }
    }  

    public override async Task<VuePersonnesPasseport?> GetByIdAsync(int id, params Expression<Func<VuePersonnesPasseport, object?>>[]? includeProperties)
    {
        try
        {
          return await _repository.GetByIdAsync(id, includeProperties);
        }
        catch (Exception ex)
        {
          throw new ResourceNotFoundException("VuePersonnesPasseport not found with idPersonne : " + id);
        }
    }
    
    public override async Task AddAsync(VuePersonnesPasseport vuePersonnesPasseport)
    {
        throw new NotSupportedException("Operation not supported for view-based entity.");
    }
    

    
    public override async Task UpdateAsync(VuePersonnesPasseport vuePersonnesPasseport)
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
        throw new InternalServerErrorException("Error while checking the existence of vue personnes passeport", ex);
      }
    }
}

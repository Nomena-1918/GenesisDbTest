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

public class CategorieService : BaseService<Categorie, int, CategorieDto>, ICategorieService
{
    private readonly ICategorieRepository _repository;

    public CategorieService(ICategorieRepository repository)
    {
        _repository = repository;
    }

    public override async Task<PagedResponse<Categorie>> GetAllAsync(
        int page, int pageSize, string? sorting,
        params Expression<Func<Categorie, object?>>[]? includes)
    {
        try
        {
            return await _repository.SearchAsync(
                _ => true, page, pageSize, sorting, includes);
        }
        catch (Exception ex)
        {
            throw new InternalServerErrorException("Error while retrieving all categorie", ex);
        }
    }

    public override async Task<PagedResponse<Categorie>> SearchAsync(
        CategorieDto searchDto,
        int page, int pageSize, string? sorting)
    {
        try
        {
            var predicate = new CategorieFilterBuilder().Build(searchDto).Combine();
            return await _repository.SearchAsync(predicate, page, pageSize, sorting );
        }
        catch (Exception ex)
        {
            throw new InternalServerErrorException("Error while searching categorie", ex);
        }
    }  

    public override async Task<Categorie?> GetByIdAsync(int id, params Expression<Func<Categorie, object?>>[]? includeProperties)
    {
        try
        {
          return await _repository.GetByIdAsync(id, includeProperties);
        }
        catch (Exception ex)
        {
          throw new ResourceNotFoundException("Categorie not found with id : " + id);
        }
    }
      
    public override async Task AddAsync(Categorie categorie)
    {
        try
        {
          await _repository.AddAsync(categorie);
        }
        catch (Exception ex)
        {
          throw new InternalServerErrorException("Error while creating categorie", ex);
        }
    }

     
    public override async Task UpdateAsync(Categorie categorie)
    {
        try
        {
          await _repository.UpdateAsync(categorie);
        }
        catch (Exception ex)
        {
          throw new InternalServerErrorException("Error while updating categorie", ex);
        }
    }

     
    public override async Task DeleteAsync(int id)
    {
      try 
      {
        await _repository.DeleteAsync(id);
      }
      catch (Exception ex)
      {
        throw new InternalServerErrorException("Error while deleting categorie", ex);
      }
    }

    public override async Task<bool> ExistsAsync(int id)
    {
      try 
      {
        return await _repository.ExistsAsync(id);
      }
      catch (Exception ex)
      {
        throw new InternalServerErrorException("Error while checking the existence of categorie", ex);
      }
    }
}

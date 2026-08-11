using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class CategorieRepository : Repository<Categorie, int>, ICategorieRepository          {
    public CategorieRepository(GenesisDbContext context) : base(context)
    {
    }
}

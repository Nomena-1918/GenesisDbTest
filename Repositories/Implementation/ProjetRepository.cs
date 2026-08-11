using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class ProjetRepository : Repository<Projet, int>, IProjetRepository          {
    public ProjetRepository(GenesisDbContext context) : base(context)
    {
    }
}

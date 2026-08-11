using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class ParticiperRepository : Repository<Participer, int>, IParticiperRepository          {
    public ParticiperRepository(GenesisDbContext context) : base(context)
    {
    }
}

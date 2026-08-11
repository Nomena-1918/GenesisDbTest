using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class PasseportRepository : Repository<Passeport, int>, IPasseportRepository          {
    public PasseportRepository(GenesisDbContext context) : base(context)
    {
    }
}

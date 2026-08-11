using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class VuePersonnesPasseportRepository : Repository<VuePersonnesPasseport, int>, IVuePersonnesPasseportRepository          {
    public VuePersonnesPasseportRepository(GenesisDbContext context) : base(context)
    {
    }
}

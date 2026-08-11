using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class VuePersonnesAdresseRepository : Repository<VuePersonnesAdresse, int>, IVuePersonnesAdresseRepository          {
    public VuePersonnesAdresseRepository(GenesisDbContext context) : base(context)
    {
    }
}

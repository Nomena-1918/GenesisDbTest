using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class AdresseRepository : Repository<Adresse, int>, IAdresseRepository          {
    public AdresseRepository(GenesisDbContext context) : base(context)
    {
    }
}

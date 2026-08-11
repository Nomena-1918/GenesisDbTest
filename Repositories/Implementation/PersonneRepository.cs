using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class PersonneRepository : Repository<Personne, int>, IPersonneRepository          {
    public PersonneRepository(GenesisDbContext context) : base(context)
    {
    }
}

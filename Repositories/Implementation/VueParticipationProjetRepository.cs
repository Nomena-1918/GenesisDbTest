using GenesisDb.Data;
using GenesisDb.Models;
using GenesisDb.Repositories.Generic;
using GenesisDb.Repositories.Interface;

namespace GenesisDb.Repositories.Implementation;

public class VueParticipationProjetRepository : Repository<VueParticipationProjet, int>, IVueParticipationProjetRepository          {
    public VueParticipationProjetRepository(GenesisDbContext context) : base(context)
    {
    }
}

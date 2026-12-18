    using GymManagementG04.DbContexts;
    using GymManagementG04.Entitys;
    using GymManagementG04.Repositorys.Interface;
    using Microsoft.EntityFrameworkCore;

    namespace GymManagementG04.Repositorys.Classes
    {
        public class SessionRepository : GenericRepository<Session>, ISessionRepositorycs
        {
            private readonly GymDbContext gymDbContext;

            public SessionRepository(GymDbContext gymDbContext) : base(gymDbContext)
            {
                this.gymDbContext = gymDbContext;
            }

            public async Task<IEnumerable<Session>> GetallAsync(CancellationToken ct)
            {
               return await gymDbContext.Sessions.Include(s=>s.Trainer).ToListAsync(ct);
            }
        }
    }

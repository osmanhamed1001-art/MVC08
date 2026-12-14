using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Classes
{
    public class MemberShipRepository :GenericRepository<MemberShip> ,IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext):base(dbContext) 
        {
           _dbContext = dbContext;
        }

        public async Task<DateTime?> GetLatestEndTime(int memberid, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.Where(M => M.MemberId == memberid && M.EndDate > now).MaxAsync(M =>(DateTime?) M.EndDate,ct);

            

        }

        public async Task<IEnumerable<MemberShip>> GetMemberShipMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? expression=null, CancellationToken ct = default)
        { 
            return expression is null ?
                await _dbContext.MemberShips.AsNoTracking().Include(m => m.Plan).Include(m => m.Member).ToListAsync(ct)
                : await _dbContext.MemberShips.AsNoTracking().Include(m => m.Plan).Include(m => m.Member).Where(expression).ToListAsync(ct);
        }
       
    }
}

 using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Classes
{
    public class PlanRepository : GenericRepository<Plan>,IplanRepository
    {
        private readonly GymDbContext _context ;

        public PlanRepository(GymDbContext context):base(context)
        {
            _context= context;
        }
        public async Task<IEnumerable<Plan>> GetAllasnyc(Expression<Func<Plan, bool>>? predicate=null, CancellationToken ct = default)
        {
            return predicate is null ?
                  await _context.Plans.AsNoTracking().ToListAsync(ct)
                  : await _context.Plans.AsNoTracking().Where(predicate).ToListAsync(ct);
              
        }

        public async Task<Plan?> GetById(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync(id, ct);
        }

        public async Task<int> upDateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {

                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}

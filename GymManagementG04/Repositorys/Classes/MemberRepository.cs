using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Classes
{
    public class MemberRepository :GenericRepository<Member> ,IMemberRepository
    {
        private readonly GymDbContext _gymDbContext;

        public MemberRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
           return await _gymDbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<Member?> FristOrDefaultAsync(Expression<Func<Member, bool>> expression, bool Tracking, CancellationToken ct = default)
        {
            return Tracking ?
                            await _gymDbContext.Members.FirstOrDefaultAsync(expression, ct) :
                            await _gymDbContext.Members.AsNoTracking().FirstOrDefaultAsync(expression, ct);

        }


        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct)
        {
           return await _gymDbContext.Members.AsNoTracking().ToListAsync(ct);

        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
         return await  _gymDbContext.Members.FindAsync(id,ct);
        }

        public async Task<int> GetAddAsync(Member entity, CancellationToken ct = default)
        {
            _gymDbContext.Members.Add(entity);
           return await SaveAsync(ct);
        }
        public async Task<int> GetUpdateAsync( CancellationToken ct = default)
        {
            return  await SaveAsync(ct);
        } 

        public async Task<int> GetDeleteAsync(Member member, CancellationToken ct)
        {
            _gymDbContext.Members.Remove(member);
            return await SaveAsync(ct);

        }

        public async Task<Member?> GetMemberWithCurrentMemberShipAsync(int id, DateTime now, CancellationToken ct = default)
        {
         return await _gymDbContext.Members
                     .AsNoTracking()
                     .Include(M => M.Plans.Where(MP => MP.EndDate > now).OrderBy(MP=>MP.StartDate).Take(1))
                     .ThenInclude(p=>p.Plan)
                     .FirstOrDefaultAsync(p => p.Id == id,ct);

            
        }


        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _gymDbContext.Members.AsNoTracking().Where(m => m.Id == memberId).Select(m=>m.photo).FirstOrDefaultAsync(ct);

        }



        //SaveChanges//
        private async Task<int> SaveAsync(CancellationToken ct )
        {
            try
            {
            return await _gymDbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex) 
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

    }
}

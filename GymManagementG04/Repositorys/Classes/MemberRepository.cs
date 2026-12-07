using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _gymDbContext;

        public MemberRepository(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }
        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct)
        {
           return await _gymDbContext.Members.AsNoTracking().ToListAsync(ct);

        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
         return await  _gymDbContext.Members.FindAsync(id,ct);
        }
    }
}

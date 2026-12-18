using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Classes;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Interface
{
    public interface IMemberRepository: IGenericRepository<Member>
    {
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct);
        Task<Member?> GetByIdAsync(int id , CancellationToken ct = default);
        Task<int> GetAddAsync(Member member, CancellationToken ct = default);
        Task<int> GetUpdateAsync( CancellationToken ct = default);
        Task<bool>  AnyAsync(Expression<Func<Member,bool>> predicate , CancellationToken ct = default);
        Task<Member?> FristOrDefaultAsync(Expression<Func<Member,bool>> expression,bool Tracking=false,CancellationToken ct = default);
        Task<int> GetDeleteAsync(Member member,CancellationToken ct );
        Task<Member?> GetMemberWithCurrentMemberShipAsync(int id ,DateTime now ,CancellationToken ct=default);
        Task<string?>GetPhotoAsync(int memberid,CancellationToken ct = default);


    }
}

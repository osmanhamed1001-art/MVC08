using GymManagementG04.Entitys;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Interface
{
    public interface IMemberShipRepository:IGenericRepository<MemberShip>
    {
        //  Task<bool> AnyAsync( Expression <Func<MemberShip,bool>> predicata, CancellationToken ct);

        Task<IEnumerable<MemberShip>> GetMemberShipMemberAndPlanAsync( Expression<Func<MemberShip,bool>>? expression=null ,CancellationToken ct = default);

        Task<DateTime?> GetLatestEndTime(int memberid, DateTime now, CancellationToken ct = default);
    }
}

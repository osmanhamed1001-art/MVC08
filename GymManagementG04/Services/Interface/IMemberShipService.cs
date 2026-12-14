using GymManagementG04.PlanViewModel.MemberShip;
using GymManagementG04.ViewModel.MemberShip;
using System.Linq.Expressions;

namespace GymManagementG04.Services.Interface
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync( CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>>GetPlanForDropDownAsync( CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>>GetMemberForDropDownAsync( CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMembershipViewModel createMembershipViewModel ,CancellationToken ct);

        Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default);
           
    }
}

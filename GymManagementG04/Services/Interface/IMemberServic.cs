using GymManagementG04.PlanViewModel.Member;

namespace GymManagementG04.Services.Interface
{
    public interface IMemberServic
    {
       Task<IEnumerable<ViewMember>> GetMemberasncy(CancellationToken ct=default);
        Task<MemberDetailsView?> GetDetails(int id, CancellationToken ct = default);
    }
}

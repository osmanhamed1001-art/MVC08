using GymManagementG04.PlanViewModel.Member;

namespace GymManagementG04.Services.Interface
{
    public interface IMemberServic
    {
        Task <bool> CreateMemberAsync(CreateMemberViewModel createMemberViewModel , CancellationToken ct  );
        Task<MemberDetailsView?> GetDetails(int id, CancellationToken ct = default);
        Task<IEnumerable<ViewMember>> GetMemberasncy(CancellationToken ct=default);
        Task<EditViewModel> GetMember(int id, CancellationToken ct);

        Task<bool> UpDateMember(int id, EditViewModel editView, CancellationToken ct);
        Task<bool> DeleteMember(int id, CancellationToken ct);

       Task<string?>GetMemberPhotoAsync(int MemberId, CancellationToken ct = default);

    }
}

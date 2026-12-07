using GymManagementG04.Entitys;

namespace GymManagementG04.Repositorys.Interface
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct);
        Task<Member?> GetByIdAsync(int id , CancellationToken ct = default);
        
    }
}

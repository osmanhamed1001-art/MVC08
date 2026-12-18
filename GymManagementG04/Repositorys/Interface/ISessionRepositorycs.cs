using GymManagementG04.Entitys;

namespace GymManagementG04.Repositorys.Interface
{
    public interface ISessionRepositorycs:IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetallAsync(CancellationToken ct);
    }
}

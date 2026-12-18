using GymManagementG04.Entitys;
using GymManagementG04.ViewModel.Session;
using System.Linq.Expressions;

namespace GymManagementG04.Services.Interface
{
    public interface ISessionService
    {

        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default);
        Task<SessionViewModel> GetDetails(int id, CancellationToken ct = default);
        Task<bool>GetCreate(CreateSessionViewModel createSessionViewModel , CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainerForDropAsync(CancellationToken ct = default);

        Task<UpdateSessionViewModel> UpdateSessions(int id ,CancellationToken ct = default);

        Task<bool>UpdateSession(int id, UpdateSessionViewModel updateSession , CancellationToken ct= default);

        Task<bool> DeleteSessionAsync(int id,CancellationToken ct = default);
        
    }
}

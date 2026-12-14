using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel.Trainer;
using System.Linq.Expressions;

namespace GymManagementG04.Services.Interface
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetTrainersAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetDetalisAsync(int id ,CancellationToken ct = default);
        Task<bool> EditAsync(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel> Updateasync(int id , CancellationToken ct = default);
        Task<bool> Updateasync( int id, TrainerToUpdateViewModel model, CancellationToken ct = default);

        Task<bool> DeleteaAsync(int id, CancellationToken ct = default);
      
    }
}

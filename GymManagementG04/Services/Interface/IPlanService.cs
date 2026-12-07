using GymManagementG04.PlanViewModel;
using GymManagementG04.PlanViewModel.Plan;

namespace GymManagementG04.Services.Interface
{
    public interface IPlanService
    {
       Task<IEnumerable<Viewplan>> GetAllAsnyc(CancellationToken ct=default);
       Task<EditPlanVievmodel?> GetPlanToUpdate(int id, CancellationToken ct=default);
       Task<bool> UpdatePlanAsync(int id, EditPlanVievmodel vievmodel, CancellationToken ct=default);
       Task<bool> ToggleUpdateStatusAsync(int id,CancellationToken ct=default);
    }
}

using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel;
using GymManagementG04.PlanViewModel.Plan;
using GymManagementG04.Repositorys.Classes;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Interface;

namespace GymManagementG04.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IplanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IplanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<Viewplan>> GetAllAsnyc(CancellationToken ct = default)
        {

            var plans = await _planRepository.GetAllasnyc(ct:ct);

            var palnview = plans.Select(x => new Viewplan()

            {
                Id = x.Id,
                Name = x.Name,
                DurationDays = x.DurationDays,
                Description = x.Description,
                Price = x.Price,
                IsActive = x.IsActive,

            });
            return palnview;
        }

        public async Task<EditPlanVievmodel?> GetPlanToUpdate(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetById(id, ct);

            if (plan is null || !plan.IsActive)
            {
             return null;
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return null;
            }
            var PlanViewModel = new EditPlanVievmodel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price

            };
            return PlanViewModel;
        }

        public async Task<bool> ToggleUpdateStatusAsync(int id, CancellationToken ct=default)
        {
            var plan = await _planRepository.GetById(id, ct);

            if (plan is null) return false;

            var flag =await _memberShipRepository.AnyAsync(m=>m.Id==id && m.EndDate > DateTime.Now,ct);
            if (flag) return false; 

           plan.IsActive=!plan.IsActive;
           plan.UpdateAt = DateTime.Now;

           return await _planRepository.upDateAsync(ct)>0;
            

        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanVievmodel vievmodel, CancellationToken ct)
        {
            var plan = await _planRepository.GetById(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return false;
            }
            plan.Price = vievmodel.Price;
            plan.Description = vievmodel.Description;
            plan.DurationDays = vievmodel.DurationDays;
            plan.UpdateAt = DateTime.Now;

           var result= await _planRepository.upDateAsync(ct);
            if (result>0) return true;
            
            return false;
        }
    }
}

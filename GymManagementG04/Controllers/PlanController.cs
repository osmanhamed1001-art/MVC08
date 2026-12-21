using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel.Plan;
using GymManagementG04.Repositorys.Classes;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementG04.Controllers
{

    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
          _planService = planService;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var palnview =await _planService.GetAllAsnyc(ct);


            //   ViewData["Data01"] = "Holle From Data01";
            //   ViewBag.Data02 = "Holle From Data02";
           //    TempData["Data03"] = "Holle From Data03";
            return View(palnview);



        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var PlanViewModel= await _planService.GetPlanToUpdate(id,ct);

            if (PlanViewModel is null)
            {
                TempData["ErrorMessage"] = "This plan can't be update";
                return RedirectToAction(nameof(Index));
            }

            return View(PlanViewModel);
        }
         
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditAsync([FromRoute]int id,EditPlanVievmodel plan , CancellationToken ct)
        {
            if (!ModelState.IsValid)  return View(plan);


            var plans = await _planService.UpdatePlanAsync(id, plan, ct);

            if (plans)
            {
                TempData["SuccessMessage"] = "plan successfully update";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "This plan can't be update";
                ModelState.AddModelError(string.Empty, "plan failed to updated");
                return View(plan);
            }

            
        }
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]

        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct) 
        {
            var result=await _planService.ToggleUpdateStatusAsync(id,ct);
            if (result)
                TempData["SuccessMessage"] = "plan status change";
            else
                TempData["ErrorMessage"] = "filed to change";

                return RedirectToAction(nameof(Index));
     
        }
        


    }
}

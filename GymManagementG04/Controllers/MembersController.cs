using GymManagementG04.PlanViewModel.Member;
using GymManagementG04.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementG04.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberServic _memberServic;

        public MembersController( IMemberServic memberServic)
        {
            _memberServic = memberServic;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
          var Result= await _memberServic.GetMemberasncy(ct);

            return View(Result);

        }
        [HttpGet]
        public async Task< IActionResult> Details(int id, CancellationToken ct = default)
        {
           var result=await _memberServic.GetDetails(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        [HttpGet]
        public async Task< IActionResult> Create()
        { 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel create , CancellationToken ct = default)
        {


            return View();
        }








    }

}

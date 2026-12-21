 using GymManagementG04.Services.Interface;
using GymManagementG04.ViewModel.MemberShip;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementG04.Controllers
{
    [Authorize]
    public class MemberShipsController : Controller
    {
        private readonly IMemberShipService _memberShipService;
          
        public MemberShipsController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }


        [HttpGet]
       public async Task<IActionResult> Index(CancellationToken ct = default)
        {
           var Membership = await _memberShipService.GetAllMemberShipAsync(ct);
            return View(Membership);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId ,  CancellationToken ct = default) 
        {

            ViewBag.Members = new SelectList(await _memberShipService.GetMemberForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlanForDropDownAsync(ct),"Id","Name");

             return View( new CreateMembershipViewModel() { MemberId= memberId ??0 ,StartDate=DateTime.Today });
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel create, CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await _memberShipService.GetMemberForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlanForDropDownAsync(ct), "Id", "Name");
            if(!ModelState.IsValid)return View(create);



            var membership =await _memberShipService.CreateMemberShipAsync(create, ct);
            if (membership)
            {
                TempData["SuccessMessage"] = "Membership Created Successfully";
                return RedirectToAction("Index");
            }
            ModelState.AddModelError(string.Empty, "can not creat Membership");




            return View(create);
        }

        [HttpPost]
        public async Task <IActionResult> Cancel(int id,CancellationToken ct =default)
        {
          
            var mps =   await _memberShipService.CancelMemberShipAsync( id, ct);

            if(mps)
            {
                TempData["SuccessMessage"] = "Membership Cancel Successfully"; 
            }
            else
            {
                TempData["ErrorMessage"] = " can't Cancel Membership";
            }

            return RedirectToAction("Index");
        }
        



    }
}

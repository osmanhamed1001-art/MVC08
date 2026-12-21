using GymManagementG04.PlanViewModel.Member;
using GymManagementG04.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementG04.Controllers
{
    [Authorize]
    public class MembersController : Controller
    {
        private readonly IMemberServic _memberServic;
        private readonly IAttachmentService _attachmentService;

        public MembersController( IMemberServic memberServic,IAttachmentService attachmentService)
        {
            _memberServic = memberServic;
            this._attachmentService = attachmentService;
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel create , CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(create);
        var result =  await  _memberServic.CreateMemberAsync(create,ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty,"Email Or Phon already exists");
                return View(create);
            }
            TempData["SuccessMessage"] = "Member Create Successfully ";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct =default)
        {


           var result= await _memberServic.GetMember(id, ct);
            if (result is null)
            {
                TempData["MessageError"] = "Member Not Found";
                return RedirectToAction("Index");
            }


            return View(result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute] int id, EditViewModel editViewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(editViewModel);


            var result = await _memberServic.UpDateMember(id,editViewModel,ct);
            if (!result) 
            {
                ModelState.AddModelError(string.Empty, "Member Not Update");
                return View(editViewModel);
            }

            TempData["SuccessMessage"] = "Member Udate Successfully ";
            return RedirectToAction(nameof(Details), new {id =id });
        }

        [HttpGet]
       public async Task <IActionResult> Delete(int id ,CancellationToken ct)
        {
           var member= await _memberServic.GetDetails(id, ct);
            if (member is null) 
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            

            return View(member);

        }
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
       public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
           var member=await _memberServic.DeleteMember(id, ct);
            if(member)
            {
                TempData["SuccessMessage"] = "Member delete Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Not Found";
            }
               return RedirectToAction("Index");

            
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default)
        {
            var photo = await _memberServic.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
          var file =  _attachmentService.GetFile(photo, "MembersPictures");
            if (file! is null) return NotFound();
            return File(file.Value.Stream, file.Value.contentType);
        }

    }

}

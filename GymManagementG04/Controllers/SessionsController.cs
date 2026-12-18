using GymManagementG04.Services.Interface;
using GymManagementG04.ViewModel.Session;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementG04.Controllers
{
    public class SessionsController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionsController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await sessionService.GetAllSessionAsync(ct);
            return View(sessions);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var session = await sessionService.GetDetails(id, ct);
            return View(session);

        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetTrainerForDropAsync(ct), "Id", "Name");

            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel creatsession,CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetTrainerForDropAsync(ct), "Id", "Name");

            if (!ModelState.IsValid) return View(creatsession);

            var session = await sessionService.GetCreate(creatsession, ct);
            if(!session)
            {
                ModelState.AddModelError(string.Empty, "Error <not create>");

                return View(creatsession);
            }

            return RedirectToAction(nameof(Index));
        
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetTrainerForDropAsync(ct), "Id", "Name");
            await sessionService.UpdateSessions(id, ct);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel viewModel , CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetTrainerForDropAsync(ct), "Id", "Name");
            if(!ModelState.IsValid)return View(viewModel);

          var session= await sessionService.UpdateSession(id, viewModel, ct);
            if (!session)
            {
                ModelState.AddModelError(string.Empty, "not Edit");
                return View(viewModel);
            }
            return RedirectToAction(nameof (Index));
            

        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
           var result=await sessionService.GetDetails(id, ct);
            if (result is null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(result);

        }

        [HttpPost]
     
        public async Task<IActionResult> DeleteConforimed(int id, CancellationToken ct = default)
        {
          var result = await sessionService.DeleteSessionAsync(id,ct);
            if (!result)
            {
                TempData["Error"] = "Session was not deleted.";
            }
            else
            {
                TempData["Success"] = "Session deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

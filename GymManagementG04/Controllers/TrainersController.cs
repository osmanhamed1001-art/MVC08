using GymManagementG04.PlanViewModel.Trainer;
using GymManagementG04.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementG04.Controllers
{
    [Authorize(Roles = "SuperAdmin")]

    public class TrainersController:Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
         var trainer = await _trainerService.GetTrainersAsync(ct );

            return View(trainer);
        }
       
        [HttpGet]
        public async Task < IActionResult> Details(int id ,CancellationToken ct = default )
        {
           var result= await _trainerService.GetDetalisAsync(id, ct);
            if (result is null)
            {
                RedirectToAction(nameof(Index));
            }

          
            return View(result);
        }
       
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            return View();
           
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainerView ,CancellationToken ct =default)
        {
            if (!ModelState.IsValid)return View(createTrainerView);
            
          
          var train= await  _trainerService.EditAsync(createTrainerView,ct);
            if (!train)
            {
                ModelState.AddModelError(string.Empty, "Error");
                return View(createTrainerView);
            }

            return RedirectToAction(nameof(Index));


        }
       
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
           var result=await _trainerService.Updateasync(id,ct);
            if (result is null)
            {
                return RedirectToAction(nameof(Index));
            }
            

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,TrainerToUpdateViewModel model,CancellationToken ct = default)
        {
             if (!ModelState.IsValid)
                return View(model);

             var result = await _trainerService.Updateasync(id, model, ct);

             if (!result)
             {
                ModelState.AddModelError(string.Empty, "Email or Phone already exists.");
               return View(model);
             }

                return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
          var result=await  _trainerService.GetDetalisAsync(id, ct);
            if (result is null)
            {
                return RedirectToAction(nameof(Index));
            }


            return View(result);
        
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConforimed(int id ,CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteaAsync(id, ct);
            if (!result)
            {
                TempData["Error"] = "Trainer was not deleted.";
            }
            else
            {
                TempData["Success"] = "Trainer deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        
        }











    }


    }


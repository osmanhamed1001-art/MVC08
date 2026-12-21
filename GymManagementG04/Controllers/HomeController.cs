using GymManagementG04.Models;
using GymManagementG04.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymManagementG04.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> logger;
        private readonly IAnalyticaService analyticaService;

        public HomeController(ILogger<HomeController> logger, IAnalyticaService analyticaService)
        {
            this.logger = logger;
            this.analyticaService = analyticaService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
          var anal= await analyticaService.GetAnalyticaDataAsync(ct);
            return View(anal);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

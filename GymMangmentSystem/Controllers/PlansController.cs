using GymMangmentSystem.Repsatories.Classes;
using GymMangmentSystem.Repsatories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystemGroup03.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlaneRepository _planeRepository = new PlanRepositry();
        public PlansController (IPlaneRepository planeRepository)
        {
            _planeRepository = planeRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planeRepository.GetAallAsync(ct);
            return View(plans);
        }
    }
}
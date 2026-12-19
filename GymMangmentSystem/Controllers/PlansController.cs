using GymManagementSystemGroup03.ViewModels;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.viewmodels;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlaneServices _planServices;

        public PlansController(IPlaneServices planServices)
        {
            _planServices = planServices;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var plans = await _planServices.GetPlansByAsync(cancellationToken);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
        {
            var planViewModel = await _planServices.GetPlanToUpdate(id, cancellationToken);
            if (planViewModel is null)
                return RedirectToAction(nameof(Index));

            return View(planViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatePlan, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(updatePlan);

            var result = await _planServices.UpdatePlanAsync(id, updatePlan, cancellationToken);
            if (result)
            {
                TempData["success message"] = "Plan Updated";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Plan failed to update");
            return View(updatePlan);
        }
    
    [HttpPost]
        public async Task<IActionResult> ToogleActive([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _planServices.ToggleActiveAsync(id, cancellationToken);
            if (result)
                TempData["success message"] = "Plan status updated";
            else
                TempData["error message"] = "Plan status can't be changed";

            return RedirectToAction(nameof(Index));
        }
    }
}
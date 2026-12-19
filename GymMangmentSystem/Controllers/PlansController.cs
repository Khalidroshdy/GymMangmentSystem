using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Classes;
using GymMangmentSystem.Repsatories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemGroup03.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlaneRepository _planeRepository;
        private readonly IMemberShipRepsitory _memberShipRepsitory;
        public PlansController(IPlaneRepository planeRepository, IMemberShipRepsitory memberShipRepsitory)
        {
            _planeRepository = planeRepository;
            _memberShipRepsitory = memberShipRepsitory;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var plans = await _planeRepository.GetAallAsync(cancellationToken);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var plan = await _planeRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMemberships = await _memberShipRepsitory.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (hasCurrentMemberships)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Plan UpdatePlan, CancellationToken cancellationToken)
        {
            var plan = await _planeRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMemberships = await _memberShipRepsitory.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (hasCurrentMemberships)
            {
                return RedirectToAction(nameof(Index));
            }

            var result = await _planeRepository.UpdateAsync(cancellationToken) > 0;
            if (result) 
            {
                TempData["success message"]="Plan Updated";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                return View(UpdatePlan);
            }
        }
        
    }
}
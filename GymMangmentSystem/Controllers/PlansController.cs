using GymManagementSystemGroup03.ViewModels;
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Classes;
using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.viewmodels;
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

            var planViewModels = plans.Select(p => new PlanViewmodel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            }).ToList();

            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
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

            var planViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
            };
            return View(planViewModel);
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel updatePlan, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(updatePlan);

            var plan = await _planeRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
                return RedirectToAction(nameof(Index));

            var hasCurrentMemberships = await _memberShipRepsitory
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (hasCurrentMemberships)
                return RedirectToAction(nameof(Index));

            plan.Description = updatePlan.Description;
            plan.Price = updatePlan.Price;
            plan.DurationDays = updatePlan.DurationDays;
            plan.UpdateAt = DateTime.Now;

            var result = await _planeRepository.UpdateAsync(cancellationToken) > 0;
            if (result)
            {
                TempData["success message"] = "Plan Updated";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Plan failed to update");
            return View(updatePlan);
        }

    }
}
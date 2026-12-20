using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Repsatories.Interfaces.GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.viewmodels;
using GymMangmentSystem.viewmodels.Plans;

namespace GymMangmentSystem.Services.Implementations
{
    public class PlanServices : IPlaneServices
    {
        private readonly IPlaneRepository _planeRepository;
        private readonly IMemberShipRepsitory _memberShipRepsitory;

        public PlanServices(IPlaneRepository planeRepository, IMemberShipRepsitory memberShipRepsitory)
        {
            _planeRepository = planeRepository;
            _memberShipRepsitory = memberShipRepsitory;
        }

        public async Task<IEnumerable<PlanViewmodel>> GetPlansByAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _planeRepository.GetAallAsync(cancellationToken);

            return plans.Select(p => new PlanViewmodel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = (int)p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            }).ToList();
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdate(int id, CancellationToken cancellationToken = default)
        {
            var plan = await _planeRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
                return null;

            var hasCurrentMemberships = await _memberShipRepsitory
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now,cancellationToken);
            if (hasCurrentMemberships)
                return null;

            return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
        }

        public async Task<bool> ToggleActiveAsync(int id, CancellationToken cancellationToken = default)
        {
            var plan = await _planeRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null)
                return false;

            if (plan.IsActive)
            {
                var hasCurrentMemberships = await _memberShipRepsitory
                    .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
                if (hasCurrentMemberships)
                    return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;

            return await _planeRepository.UpdateAsync(cancellationToken) > 0;
        }

        public Task<bool> ToogleActivationAsync(int Planid, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default)
        {
            var plan = await _planeRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
                return false;

            var hasCurrentMemberships = await _memberShipRepsitory
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (hasCurrentMemberships)
                return false;

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdateAt = DateTime.Now;

            return await _planeRepository.UpdateAsync(cancellationToken) > 0;
        }
    }
}
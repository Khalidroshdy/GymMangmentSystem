using GymMangmentSystem.viewmodels;
using GymMangmentSystem.viewmodels.Plans;

namespace GymMangmentSystem.Services.Interfaces

{
    public interface IPlaneServices

    {
        public Task<IEnumerable<PlanViewmodel>> GetPlansByAsync(CancellationToken cancellationToken = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdate(int id, CancellationToken cancellationToken = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default);
        Task<bool>ToogleActivationAsync(int Planid, CancellationToken cancellationToken = default);
        Task<bool> ToggleActiveAsync(int id, CancellationToken cancellationToken);
    }
}

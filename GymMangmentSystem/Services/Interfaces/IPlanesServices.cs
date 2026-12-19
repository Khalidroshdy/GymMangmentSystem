using GymManagementSystemGroup03.ViewModels;
using GymMangmentSystem.viewmodels;

namespace GymMangmentSystem.Services.Interfaces

{
    public interface IPlaneServices

    {
        public Task<IEnumerable<PlanViewmodel>> GetPlansByAsync(CancellationToken cancellationToken = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdate(int id, CancellationToken cancellationToken = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default);
    }
}

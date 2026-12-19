using GymMangmentSystem.Models.Entities;

namespace GymMangmentSystem.Repsatories.Interfaces
{
    public interface IPlaneRepository
    {
        Task<IEnumerable<Plan>> GetAallAsync(CancellationToken ct = default);
        
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Interfaces;

namespace GymMangmentSystem.Repsatories.Classes
{
    public class FakeRepo : IPlaneRepository
    {
        public Task<IEnumerable<Plan>> GetAallAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}

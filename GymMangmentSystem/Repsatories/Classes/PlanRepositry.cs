using GymManagementSystemGroup03;
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Repsatories.Classes
{
    public class PlanRepositry : IPlaneRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepositry(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAallAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
using GymManagementSystemGroup03;
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Repsatories.Interfaces.GymMangmentSystem.Repsatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystem.Repsatories.Classes
{
    public class MemberShiprepo : IMemberShipRepsitory
    {
        private readonly GymDbContext _dbContext;
        public MemberShiprepo(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, cancellationToken);
        }
    }
}

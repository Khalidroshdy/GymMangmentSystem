using GymMangmentSystem.Models.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystem.Repsatories.Interfaces
{
    public interface IMemberShipRepsitory
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken cancellationToken = default);
    }
}

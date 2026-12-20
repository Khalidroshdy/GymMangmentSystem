using System.Linq.Expressions;
using GymMangmentSystem.Models.Entities;

namespace GymMangmentSystem.Repsatories.Interfaces
{
    public interface IMemberShipRepsitory
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
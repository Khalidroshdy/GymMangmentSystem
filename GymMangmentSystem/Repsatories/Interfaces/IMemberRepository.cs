using GymMangmentSystem.Models.Entities;

namespace GymMangmentSystem.Repsatories.Interfaces
{
    using System.Linq.Expressions;

    namespace GymMangmentSystem.Repsatories.Interfaces
    {
        public interface IMemberShipRepsitory
        {
            Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
        }
    }
}
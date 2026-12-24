using GymMangmentSystem.Models.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystem.Repsatories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembership(
            int id,
            DateTime referenceDate,
            CancellationToken ct = default);
        Task<bool> CreateAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);
    }
}
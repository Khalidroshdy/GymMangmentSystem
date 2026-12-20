using GymMangmentSystem.Models.Entities;

namespace GymMangmentSystem.Repsatories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default);
    }
}
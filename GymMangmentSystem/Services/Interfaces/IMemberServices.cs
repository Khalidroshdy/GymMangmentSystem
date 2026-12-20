using GymMangmentSystem.viewmodels.Members;

namespace GymMangmentSystem.Services.Interfaces
{
    public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool>CreateMemberAsync(CreateMemberViewModel viewModel, CancellationToken ct = default);
    }
}
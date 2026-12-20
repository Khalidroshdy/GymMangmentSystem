using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.viewmodels.Members;

namespace GymMangmentSystem.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepository _memberrepo;

        public MemberServices(IMemberRepository memberrepo)
        {
            _memberrepo = memberrepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberrepo.GetAllMembersAsync(ct);

            return members.Select(x => new MemberViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Gender = x.Gender.ToString()
            }).ToList();
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberrepo.GetMemberWithMembershipAsync(id, ct);
            if (member is null)
                return null;

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.address.BuldingNumber}-{member.address.Country}-{member.address.City}",
                PlanName = member.MemberShipSubscriptions.FirstOrDefault()?.Plan.Name ?? string.Empty,

                MemberShipStatus = member.MemberShipSubscriptions.FirstOrDefault()?.Status.ToString() ?? string.Empty,

                MemberShipStartDate = member.MemberShipSubscriptions.FirstOrDefault()?.StartDate.ToString() ?? string.Empty,

                MemberShipEndDate = member.MemberShipSubscriptions.FirstOrDefault()?.EndDate.ToString() ?? string.Empty

            };
        }
    }
}
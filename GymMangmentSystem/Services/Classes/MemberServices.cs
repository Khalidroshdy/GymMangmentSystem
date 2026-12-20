using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.viewmodels.Members;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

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

                MembershipStatus = member.MemberShipSubscriptions.FirstOrDefault()?.Status.ToString() ?? string.Empty,

                MembershipStartDate = member.MemberShipSubscriptions.FirstOrDefault()?.StartDate.ToString() ?? string.Empty,

                MembershipEndDate = member.MemberShipSubscriptions.FirstOrDefault()?.EndDate.ToString() ?? string.Empty

            };
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Today.AddYears(-16));
            if (!isOldEnough)
                return false;

            var isPhoneExists = await _memberrepo.AnyAsync(m => m.Phone == model.Phone, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _memberrepo.AnyAsync(m => m.Email == model.Email, ct);
            if (isEmailExists)
                return false;

            var member = new Member
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth.ToDateTime(TimeOnly.MinValue)
            };

            return await _memberrepo.AddAsync(member, ct) > 0;
        }
    }
}
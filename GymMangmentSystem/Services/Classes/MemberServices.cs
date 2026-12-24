using AutoMapper;
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.viewmodels.Members;

namespace GymMangmentSystem.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepository _memberrepo;
        private readonly IMapper _mapper;

        public MemberServices(IMemberRepository memberrepo, IMapper mapper)
        {
            _memberrepo = memberrepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberrepo.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetail(int id, CancellationToken cancellationToken = default)
        {
            var now = DateTime.Today;
            var member = await _memberrepo.GetMemberWithCurrentOrUpcomingMembership(
                id,
                now,
                cancellationToken);

            if (member is null)
            {
                return null;
            }

            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);

            var subscription = member.MemberShipSubscriptions
                .OrderByDescending(ms => ms.StartDate)
                .FirstOrDefault();

            if (subscription is not null)
            {
                viewModel.MembershipStatus = subscription.StartDate <= now
                    ? "Active"
                    : "UpComing";
            }

            return viewModel;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var cutoffDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-16));
            if (model.DateOfBirth > cutoffDate)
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

        public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
            => GetMemberDetail(id, ct);
    }
}
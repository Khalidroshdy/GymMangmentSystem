using GymMangmentSystem.Repsatories.Interfaces;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.viewmodels.Members;

namespace GymMangmentSystem.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepository _memberrepo;

        public MemberServices(IMemberRepository memberrepo) {
            _memberrepo = memberrepo;
        }
public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var members=await _memberrepo.GetAllMembersAsync(ct);
            return members.Select(x => new MemberViewModel()
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Gender = x.Gender.ToString(),


            }
            ); 

                
        }
    }
}

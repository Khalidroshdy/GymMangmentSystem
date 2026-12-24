using AutoMapper;
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.viewmodels.Members;
using Microsoft.Extensions.Options;

namespace GymMangmentSystem
{
    public class MappingProfile:Profile
    {
        public MappingProfile() {
            MapMember();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, Options =>
                {
                    Options.MapFrom(src => src.Gender.ToString());
                }
                );
            CreateMap<Member, MemberDetailsViewModel>()
                 .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                     src.address == null
                         ? null
                         : $"$\"{{src.address.BuildingNumber}} {{src.address.Street}}, {{src.address.City}}\""))
                 .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src =>
                     src.MemberShipSubscriptions
                         .Select(ms => ms.Plan.Name)
                         .FirstOrDefault()))
                 .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src =>
                     src.MemberShipSubscriptions.Any()
                         ? src.MemberShipSubscriptions.First().StartDate.ToShortDateString()
                         : null))
                 .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src =>
                     src.MemberShipSubscriptions.Any()
                         ? src.MemberShipSubscriptions.First().EndDate.ToShortDateString()
                         : null))
                 .ForMember(dest => dest.MembershipStatus, opt => opt.Ignore());


        }
    }
}

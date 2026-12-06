namespace GymMangmentSystem.Models.Entities
{
    public class Member:GymUser
    {
        public string ? Photo {  get; set; }
       public ICollection<Member> MemberShipSubscreption { get; set; } = default;


    }
}

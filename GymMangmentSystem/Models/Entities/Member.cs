namespace GymMangmentSystem.Models.Entities
{
    public class Member:GymUser
    {
        public string ? Photo {  get; set; }
        public ICollection<MemberShip> MemberShipSubscriptions { get; set; } = new List<MemberShip>();

        public static implicit operator Member(Member v)
        {
            throw new NotImplementedException();
        }
    }
}

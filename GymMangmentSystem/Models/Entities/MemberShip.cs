namespace GymMangmentSystem.Models.Entities
{
    public class MemberShip:BaseClass
    {

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Member member { get; set; } = default;
        public int MemberID { get; set; } = default;
        public Plan plan { get; set; }
        public int PlanID { get; set; }
        public string staus => StartDate > DateTime.Now ? "upcoming" : EndDate > DateTime.Now ? "Active" : "Expired";
       
    }
}

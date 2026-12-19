using GymMangmentSystem.Models.Entities;

namespace GymMangmentSystem.viewmodels
{
    public class PlanViewmodel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public int price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemberShip> PlanSubscriptions { get; set; } = new List<MemberShip>();
    }
}

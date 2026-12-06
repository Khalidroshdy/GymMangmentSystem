namespace GymMangmentSystem.Models.Entities
{
    public class Plan:BaseClass
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; }= default!;
        public int DurationDays { get; set; }
        public int price { get; set; }
        public bool IsActive { get; set; }
       public ICollection<Plan> Plans { get; set; }
    }
}

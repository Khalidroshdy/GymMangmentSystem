using GymMangmentSystem.Models.Entities;

namespace GymMangmentSystem.viewmodels
{
    public class PlanViewmodel
    {
        internal object PlanName;

        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public Decimal Price { get; set; }
        public bool IsActive { get; set; }
        public object PLanName { get; internal set; }
    }
}

using GymMangmentSystem.Models.Entities.Enums;

namespace GymMangmentSystem.Models.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialization { get; set; }
        public ICollection<Session> Sessions { get; set; } = default;

    }
}

using GymMangmentSystem.Models.Entities.Enums;

namespace GymMangmentSystem.Models.Entities
{
    public class GymUser:BaseClass
    {
        public string Name { get; set; } = default;

        public string Email { get; set; } = default;
        public string Phone { get; set; } = default;
        public DateTime DateOfBirth { get; set; }
        public Address address { get; set; }
        public Gender? Gender
        { get; set; }

    }
}

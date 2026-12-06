namespace GymMangmentSystem.Models.Entities
{
    public class Session
    {
        public string Description { get; set; } = default;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Trainer trainer { get; set; } = default;
        public int TrainerId { get; set; }

    }
}

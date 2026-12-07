namespace GymMangmentSystem.Models.Entities
{
    public abstract class BaseClass
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ?UpdateAt { get; set; }


    }
}

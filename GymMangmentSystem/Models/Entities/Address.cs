using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Models.Entities
{
    [Owned]
    public class Address
    {
        public int BuldingNumber {  get; set; }
        public string City { get; set; } = default;
        public string Country { get; set; } = default;


    }
}

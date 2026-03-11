using System.ComponentModel.DataAnnotations;

namespace PracticeProject1.Models
{
    public class Turf
    {
        public Guid Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        [Required]
        public string Location { get; set; }

        public string Description { get; set; }

        [Required]
        public decimal PricePerHour { get; set; }

        public string ImageUrl { get; set; }

        public Guid OwnerId { get; set; }
        public User Owner { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Slot> Slots { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}

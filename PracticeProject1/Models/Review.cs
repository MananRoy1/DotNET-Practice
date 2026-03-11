using System.ComponentModel.DataAnnotations;

namespace PracticeProject1.Models
{
    public class Review
    {
        public Guid Id { get; set; }

        public Guid TurfId { get; set; }
        public Turf Turf { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(500)]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

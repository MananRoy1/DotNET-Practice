using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PracticeProject1.Models
{
    public enum UserRole
    {
        Player = 0,
        Owner = 1,
        Admin = 2,
    }

    public class User
    {
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public UserRole UserRole { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Turf> OwnedTurfs { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using PracticeProject1.Models;

namespace PracticeProject1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Turf> Turfs { get; set; }
        public DbSet<Slot> Slots { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureUser(modelBuilder);
            ConfigureTurf(modelBuilder);
            ConfigureSlot(modelBuilder);
            ConfigureBooking(modelBuilder);
            ConfigureReview(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Name).IsRequired().HasMaxLength(50);

                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);

                entity.HasIndex(u => u.Email).IsUnique();

                entity.Property(u => u.PasswordHash).IsRequired();

                entity.Property(u => u.UserRole).HasConversion<string>().IsRequired();

                entity.Property(u => u.CreatedAt).HasDefaultValueSql("NOW()");
            });
        }

        private void ConfigureTurf(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Turf>(entity =>
            {
                entity.HasKey(t => t.Id);

                entity.Property(t => t.Name).IsRequired().HasMaxLength(150);

                entity.Property(t => t.Location).IsRequired().HasMaxLength(200);

                entity.Property(t => t.Description).HasMaxLength(1000);

                entity.Property(t => t.PricePerHour).HasColumnType("decimal(10,2)").IsRequired();

                entity.Property(t => t.CreatedAt).HasDefaultValueSql("NOW()");

                entity
                    .HasOne(t => t.Owner)
                    .WithMany(u => u.OwnedTurfs)
                    .HasForeignKey(t => t.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureSlot(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Slot>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.Property(s => s.IsBooked).HasDefaultValue(false);

                entity
                    .HasOne(s => s.Turf)
                    .WithMany(t => t.Slots)
                    .HasForeignKey(s => s.TurfId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity
                    .HasIndex(s => new
                    {
                        s.TurfId,
                        s.Date,
                        s.StartTime,
                    })
                    .IsUnique();
            });
        }

        private void ConfigureBooking(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(b => b.Id);

                entity.Property(b => b.TotalAmount).HasColumnType("decimal(10,2)").IsRequired();

                entity.Property(b => b.BookingStatus).HasConversion<string>().IsRequired();

                entity.Property(b => b.PaymentStatus).HasConversion<string>().IsRequired();

                entity.Property(b => b.CreatedAt).HasDefaultValueSql("NOW()");

                entity
                    .HasOne(b => b.User)
                    .WithMany(u => u.Bookings)
                    .HasForeignKey(b => b.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(b => b.Turf)
                    .WithMany()
                    .HasForeignKey(b => b.TurfId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(b => b.Slot)
                    .WithMany()
                    .HasForeignKey(b => b.SlotId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureReview(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.Property(r => r.Rating).IsRequired();

                entity.Property(r => r.Comment).HasMaxLength(500);

                entity.Property(r => r.CreatedAt).HasDefaultValueSql("NOW()");

                entity
                    .HasOne(r => r.User)
                    .WithMany()
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(r => r.Turf)
                    .WithMany(t => t.Reviews)
                    .HasForeignKey(r => r.TurfId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(r => new { r.UserId, r.TurfId }).IsUnique();
            });
        }
    }
}

// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using WFC.API.Models.Entities;

namespace WFC.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Match> Matches { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<WaitingList> WaitingLists { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<NotificationLog> NotificationLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Match Configuration
            modelBuilder.Entity<Match>(entity =>
            {
                entity.HasKey(e => e.MatchId);
                entity.Property(e => e.PricePerSlot).HasColumnType("decimal(10,2)");
                entity.HasIndex(e => e.MatchDate);
                entity.HasIndex(e => e.IsActive);

                entity.HasMany(e => e.Bookings)
                    .WithOne(b => b.Match)
                    .HasForeignKey(b => b.MatchId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.WaitingLists)
                    .WithOne(w => w.Match)
                    .HasForeignKey(w => w.MatchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Booking Configuration
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(e => e.BookingId);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)");
                entity.HasIndex(e => e.MatchId);
                entity.HasIndex(e => e.MobileNumber);
                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.BookingStatus);
                entity.HasIndex(e => e.PaymentStatus);

                entity.HasMany(e => e.Payments)
                    .WithOne(p => p.Booking)
                    .HasForeignKey(p => p.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Payment Configuration
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);
                entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
                entity.Property(e => e.RefundAmount).HasColumnType("decimal(10,2)");
                entity.HasIndex(e => e.RazorpayOrderId);
            });

            // WaitingList Configuration
            modelBuilder.Entity<WaitingList>(entity =>
            {
                entity.HasKey(e => e.WaitingListId);
                entity.HasIndex(e => e.MatchId);
                entity.HasIndex(e => e.Status);
            });

            // AdminUser Configuration
            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.HasKey(e => e.AdminId);
                entity.HasIndex(e => e.Username).IsUnique();
            });

            // NotificationLog Configuration
            modelBuilder.Entity<NotificationLog>(entity =>
            {
                entity.HasKey(e => e.NotificationId);
            });
        }
    }
}
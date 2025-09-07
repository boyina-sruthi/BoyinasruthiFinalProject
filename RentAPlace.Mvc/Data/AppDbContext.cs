using Microsoft.EntityFrameworkCore;
using RentAPlace.Mvc.Models;

namespace RentAPlace.Mvc.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyImage> PropertyImages { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Property>().Property(p => p.PricePerNight).HasPrecision(18, 2);

            // User - Property (One Owner → Many Properties)
            modelBuilder.Entity<Property>()
                .HasOne(p => p.Owner)
                .WithMany(u => u.Properties)
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Reservation (One User → Many Reservations)
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);
            // //PROPERTY-rESERVATION
            // modelBuilder.Entity<Reservation>()
            // .HasOne(r => r.Property)
            // .WithMany(p => p.Reservations)
            // .HasForeignKey(r => r.PropertyId)
            // .OnDelete(DeleteBehavior.Cascade);

            // Property - Reservation (One Property → Many Reservations)
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Property)
                .WithMany(p => p.Reservations)
                .HasForeignKey(r => r.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Property - PropertyImage (One Property → Many Images)
            modelBuilder.Entity<PropertyImage>()
                .HasOne<Property>()
                .WithMany(p => p.PropertyImages)
                .HasForeignKey(pi => pi.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Message (Sender → Many SentMessages, Receiver → Many ReceivedMessages)
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction);

            // Message - Reservation (Optional)
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Reservation)
                .WithMany()
                .HasForeignKey(m => m.ReservationId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using EventEase.Models;

namespace EventEase.Data
{
    public class EventEaseContext : DbContext
    {
        public EventEaseContext(DbContextOptions<EventEaseContext> options)
            : base(options)
        {
        }

        // CHANGE THESE TO PLURAL (add 's' to match controller expectations)
        public DbSet<Venue> Venues { get; set; } = default!;    // Was 'Venue'
        public DbSet<Event> Events { get; set; } = default!;    // Was 'Event'  
        public DbSet<Booking> Bookings { get; set; } = default!; // Was 'Booking'

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optional: Prevent double bookings
            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.VenueId, b.BookingDate })
                .IsUnique();
        }
    }
}
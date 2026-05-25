using Microsoft.EntityFrameworkCore;

namespace TicketBooking.Models
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options) 
        {
        }
        public DbSet<Event> Events => Set<Event>();
    }
}


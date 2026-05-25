namespace TicketBooking.Models
{
    public interface IBookingRepository
    {
        IQueryable<Event> Events { get; }
    }
}

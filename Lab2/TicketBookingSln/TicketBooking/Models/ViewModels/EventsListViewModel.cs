using System.Collections.Generic;

namespace TicketBooking.Models.ViewModels
{
    public class EventsListViewModel
    {
        public required IEnumerable<Event> Events { get; set; }
        public required PagingInfo PagingInfo { get; set; }
        public string? CurrentCategory { get; set; }

    }
}

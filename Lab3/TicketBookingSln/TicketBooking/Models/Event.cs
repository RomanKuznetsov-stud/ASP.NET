using System.ComponentModel.DataAnnotations.Schema;

namespace TicketBooking.Models
{
    public class Event
    {
        public long? EventID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        public decimal Price { get; set; } 
        public string Category { get; set; } = string.Empty;
    }
}
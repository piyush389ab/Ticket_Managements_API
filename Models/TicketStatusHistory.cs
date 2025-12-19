using System.ComponentModel.DataAnnotations;
using Ticket_Management_API.Entities;

namespace Ticket_Management_API.Models
{
    public class TicketStatusHistory
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int TicketId { get; set; }
        [Required]
        public string OldStatus { get; set; }
        [Required]
        public string NewStatus { get; set; }
        [Required]
        public Guid ChangedByUserId { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public Ticket? Ticket { get; set; }
        public Users? ChangedByUser { get; set; }




    }
}

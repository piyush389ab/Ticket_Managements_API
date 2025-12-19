using System.ComponentModel.DataAnnotations;
using Ticket_Management_API.Entities;

namespace Ticket_Management_API.Models
{
    public class TicketComment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TicketId { get; set; }

        [Required]
        public string CommentText { get; set; } = null!;

        [Required]
        public Guid CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Ticket? Ticket { get; set; }
        public Users? CreatedByUser { get; set; }
    }
}

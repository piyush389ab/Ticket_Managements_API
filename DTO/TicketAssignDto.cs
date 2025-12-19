using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_API.DTO
{
    public class TicketAssignDto
    {
        [Required]
        public Guid AgentId { get; set; }
    }
}

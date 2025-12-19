using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_API.DTO
{
    public class TicketCommentCreateDto
    {
        [Required, MinLength(2), MaxLength(1000)]
        public string CommentText { get; set; } = null!;
    }
}

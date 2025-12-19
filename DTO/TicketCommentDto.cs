namespace Ticket_Management_API.DTO
{
    public class TicketCommentDto
    {
        public int Id { get; set; }
        public string CommentText { get; set; } 
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

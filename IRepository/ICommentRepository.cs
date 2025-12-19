using Ticket_Management_API.Models;

namespace Ticket_Management_API.IRepository
{
    public interface ICommentRepository
    {
        Task AddAsync(TicketComment comment);
        Task<List<TicketComment>> GetByTicketIdAsync(int ticketId);
        Task SaveAsync();
    }
}

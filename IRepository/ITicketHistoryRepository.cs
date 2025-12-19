using Ticket_Management_API.Models;

namespace Ticket_Management_API.IRepository
{
    public interface ITicketHistoryRepository
    {
        Task AddAsync(TicketStatusHistory history);
        Task SaveAsync();
    }
}

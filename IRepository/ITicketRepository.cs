using HelpDeskLite.API.DTOs.Tickets;
using Ticket_Management_API.Models;

namespace Ticket_Management_API.IRepository
{
    public interface ITicketRepository
    {
        Task AddAsync(Ticket ticket);
        Task<Ticket?> GetByIdAsync(int id);
        Task<List<Ticket>> GetAllAsync();
        Task<List<Ticket>> GetByUserAsync(Guid userId);
        Task<List<Ticket>> GetAssignedToAgentAsync(Guid agentId);
        Task<int> GetLastTicketNumberAsync();
        Task SaveAsync();

        Task<(List<Ticket> tickets, int totalCount)>
            GetFilteredAsync(TicketFilterDto filter, Guid? userId, string role);
    }
}

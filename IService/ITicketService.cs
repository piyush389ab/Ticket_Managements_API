using HelpDeskLite.API.DTOs.Tickets;
using Ticket_Management_API.Models;

namespace Ticket_Management_API.IService
{
    public interface ITicketService
    {
        Task<Ticket> CreateAsync(TicketCreateDto dto, Guid userId);
        Task AssignAsync(int ticketId, Guid agentId, Guid adminId);
        Task StartAsync(int ticketId, Guid agentId);
        Task ResolveAsync(int ticketId, Guid agentId);
        Task CloseAsync(int ticketId, Guid userId, string role);
        Task<(List<Ticket>, int)> GetFilteredAsync(TicketFilterDto filter, Guid userId, string role);
        Task<Ticket> GetByIdAsync(int ticketId, Guid userId, string role);

    }
}

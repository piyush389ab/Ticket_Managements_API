using Ticket_Management_API.DTO;
using Ticket_Management_API.Models;

namespace Ticket_Management_API.IService
{
    public interface ICommentService
    {

        Task AddCommentAsync(int ticketId,
            TicketCommentCreateDto dto,
            Guid userId,
            string role

        );
        Task<List<TicketCommentDto>> GetCommentsAsync(
     int ticketId,
     Guid userId,
     string role);

    }
}

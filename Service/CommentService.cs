using HelpDeskLite.API.DTOs.Tickets;

using HelpDeskLite.API.Repositories;
using HelpDeskLite.API.Repositories.Implementations;
using Ticket_Management_API.DTO;
using Ticket_Management_API.IRepository;
using Ticket_Management_API.IService;
using Ticket_Management_API.Models;

namespace HelpDeskLite.API.Services.Comments
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepo;
        private readonly ITicketRepository _ticketRepo;

        public CommentService(
            ICommentRepository commentRepo,
            ITicketRepository ticketRepo)
        {
            _commentRepo = commentRepo;
            _ticketRepo = ticketRepo;
        }

        public async Task AddCommentAsync(int ticketId, TicketCommentCreateDto dto,Guid userId,
 string role)
        {
            var ticket = await _ticketRepo.GetByIdAsync(ticketId)
                ?? throw new Exception("Ticket not found");

            //  Permission checks
            if (role == "User" && ticket.CreatedByUserId != userId)
                throw new Exception("You can comment only on your own ticket");

            if (role == "Agent" && ticket.AssignedToAgentId != userId)
                throw new Exception("You are not assigned to this ticket");

            // Admin → no restriction

            var comment = new TicketComment
            {
                TicketId = ticketId,
                CommentText = dto.CommentText,
                CreatedByUserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _commentRepo.AddAsync(comment);
            await _commentRepo.SaveAsync();
        }

        public async Task<List<TicketCommentDto>> GetCommentsAsync(
     int ticketId,
     Guid userId,
     string role)
        {
            var ticket = await _ticketRepo.GetByIdAsync(ticketId)
                ?? throw new Exception("Ticket not found");

            if (role == "User" && ticket.CreatedByUserId != userId)
                throw new Exception("You are not allowed to view comments");

            if (role == "Agent" && ticket.AssignedToAgentId != userId)
                throw new Exception("You are not allowed to view comments");


            var comments = await _commentRepo.GetByTicketIdAsync(ticketId);

            return comments.Select(c => new TicketCommentDto
            {
                Id = c.Id,
                CommentText = c.CommentText,
                CreatedByUserId = c.CreatedByUserId,
                CreatedAt = c.CreatedAt
            }).ToList();
        }

    }
}

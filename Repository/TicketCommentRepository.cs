using HelpDeskLite.API.Data;

using Microsoft.EntityFrameworkCore;
using Ticket_Management_API.Data;
using Ticket_Management_API.IRepository;
using Ticket_Management_API.Models;

namespace HelpDeskLite.API.Repositories.Implementations
{
    public class TicketCommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public TicketCommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TicketComment comment)
        {
            await _context.TicketComments.AddAsync(comment);
        }

        public async Task<List<TicketComment>> GetByTicketIdAsync(int ticketId)
        {
            return await _context.TicketComments
                .Where(x => x.TicketId == ticketId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

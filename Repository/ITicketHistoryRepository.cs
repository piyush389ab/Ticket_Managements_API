using HelpDeskLite.API.Data;

using Ticket_Management_API.Data;
using Ticket_Management_API.IRepository;
using Ticket_Management_API.Models;

namespace HelpDeskLite.API.Repositories.Implementations
{
    public class TicketHistoryRepository : ITicketHistoryRepository
    {
        private readonly ApplicationDbContext _context;

        public TicketHistoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TicketStatusHistory history)
        {
            await _context.TicketStatusHistories.AddAsync(history);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

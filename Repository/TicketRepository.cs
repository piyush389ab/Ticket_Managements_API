namespace Ticket_Management_API.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Ticket_Management_API.Data;
    using Ticket_Management_API.IRepository;
    using Ticket_Management_API.Models;

    namespace HelpDeskLite.API.Repositories.Implementations
    {
        public class TicketRepository : ITicketRepository
        {
            private readonly ApplicationDbContext _context;

            public TicketRepository(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task AddAsync(Ticket ticket)
                => await _context.Tickets.AddAsync(ticket);

            public async Task<Ticket?> GetByIdAsync(int id)
            {
                return await _context.Tickets
                    .FirstOrDefaultAsync(x => x.Id == id);
            }
            public async Task<List<Ticket>> GetAllAsync()
                => await _context.Tickets.ToListAsync();

            public async Task<List<Ticket>> GetByUserAsync(Guid userId)
                => await _context.Tickets
                    .Where(x => x.CreatedByUserId == userId)
                    .ToListAsync();

            public async Task<List<Ticket>> GetAssignedToAgentAsync(Guid agentId)
                => await _context.Tickets
                    .Where(x => x.AssignedToAgentId == agentId)
                    .ToListAsync();

            public async Task<int> GetLastTicketNumberAsync()
            {
                var lastTicketNo = await _context.Tickets
                    .OrderByDescending(t => t.Id)
                    .Select(t => t.TicketNo)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(lastTicketNo))
                    return 0;

                return int.Parse(lastTicketNo.Split('-')[1]);
            }


            public async Task SaveAsync()
                => await _context.SaveChangesAsync();

            public async Task<(List<Ticket> tickets, int totalCount)> GetFilteredAsync(global::HelpDeskLite.API.DTOs.Tickets.TicketFilterDto filter, Guid? userId, string role)
            {
                var query = _context.Tickets.AsQueryable();

                //  Role based data
                if (role == "User")
                    query = query.Where(x => x.CreatedByUserId == userId);
                else if (role == "Agent")
                    query = query.Where(x => x.AssignedToAgentId == userId);

                //  Filters
                if (!string.IsNullOrEmpty(filter.Status))
                    query = query.Where(x => x.Status == filter.Status);

                if (!string.IsNullOrEmpty(filter.Priority))
                    query = query.Where(x => x.Priority == filter.Priority);

                if (filter.CategoryId.HasValue)
                    query = query.Where(x => x.CategoryId == filter.CategoryId);

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.CreatedAt >= filter.FromDate);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.CreatedAt <= filter.ToDate);

                if (!string.IsNullOrEmpty(filter.Search))
                    query = query.Where(x =>
                        x.Title.Contains(filter.Search) ||
                        x.TicketNo.Contains(filter.Search));

                var totalCount = await query.CountAsync();

                // Sorting
                query = filter.Order.ToLower() == "asc"
                    ? query.OrderBy(x => x.CreatedAt)
                    : query.OrderByDescending(x => x.CreatedAt);

                //  Pagination
                var tickets = await query
                    .Skip((filter.Page - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .ToListAsync();

                return (tickets, totalCount);
            }
        }
        }

    }



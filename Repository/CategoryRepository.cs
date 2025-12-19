using HelpDeskLite.API.Data;

using Microsoft.EntityFrameworkCore;
using Ticket_Management_API.Data;
using Ticket_Management_API.IRepository;
using Ticket_Management_API.Models;

namespace HelpDeskLite.API.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Category>> GetActiveAsync()
        {
            return await _context.Categories
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Categories.AnyAsync(x => x.Name == name);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

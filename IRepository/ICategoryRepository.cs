using Ticket_Management_API.Models;

namespace Ticket_Management_API.IRepository
{
    public interface ICategoryRepository
    {
        Task AddAsync(Category category);
        Task<Category?> GetByIdAsync(int id);
        Task<List<Category>> GetActiveAsync();
        Task<bool> ExistsByNameAsync(string name);
        Task SaveAsync();
    }
}

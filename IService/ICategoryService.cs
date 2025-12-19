
using Ticket_Management_API.DTO;
using Ticket_Management_API.Models;

namespace HelpDeskLite.API.Services.Categories
{
    public interface ICategoryService
    {
        Task<Category> CreateAsync(CategoryCreateDto dto);
        Task<List<Category>> GetAllAsync();
        Task<Category> UpdateAsync(int id, CategoryUpdateDto dto);
        Task DeleteAsync(int id);
    }
}

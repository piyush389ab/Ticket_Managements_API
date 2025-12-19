
using HelpDeskLite.API.Repositories;
using Ticket_Management_API.DTO;
using Ticket_Management_API.IRepository;
using Ticket_Management_API.Models;

namespace HelpDeskLite.API.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<Category> CreateAsync(CategoryCreateDto dto)
        {
            var exists = await _repo.ExistsByNameAsync(dto.Name);

            if (exists)
                return null!; 

            var category = new Category
            {
                Name = dto.Name,
                IsActive = true
            };

            await _repo.AddAsync(category);
            await _repo.SaveAsync();

            return category;
        }


        public async Task<List<Category>> GetAllAsync()
        {
            return await _repo.GetActiveAsync();
        }

        public async Task<Category> UpdateAsync(int id, CategoryUpdateDto dto)
        {
            var category = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Category not found");

            category.Name = dto.Name;
            await _repo.SaveAsync();

            return category;
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Category not found");

            category.IsActive = false; 
            await _repo.SaveAsync();
        }
    }
}

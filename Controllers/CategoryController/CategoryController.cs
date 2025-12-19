
using HelpDeskLite.API.Services.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticket_Management_API.DTO;

namespace HelpDeskLite.API.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        // Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CategoryCreateDto dto)
        {
            var category = await _service.CreateAsync(dto);

            if (category == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Category already exists"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Category created",
                data = category
            });
        }

        [Authorize(Roles ="Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _service.GetAllAsync();
            return Ok(new
            {
                success = true,
                data = categories
            });
        }

       
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoryUpdateDto dto)
        {
            var category = await _service.UpdateAsync(id, dto);
            return Ok(new
            {
                success = true,
                message = "Category updated successfylly",
                data = category
            });
        }

        
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new
            {
                success = true,
                message = "Category deleted (soft)"
            });
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_API.DTO
{
    public class CategoryCreateDto
    {
        [Required]
        [MinLength(3)]
        public string Name { get; set; } = null!;
    }
}

using System.ComponentModel.DataAnnotations;

namespace HelpDeskLite.API.DTOs.Tickets
{
    public class TicketCreateDto
    {
        [Required, MinLength(5), MaxLength(100)]
        public string Title { get; set; } = null!;

        [Required, MinLength(10), MaxLength(2000)]
        public string Description { get; set; } = null!;

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public string Priority { get; set; }  // Low / Medium / High
    }
}

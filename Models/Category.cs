using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Ticket_Management_API.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string ?Name { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public ICollection<Ticket>? Tickets { get; set; }
    }
}

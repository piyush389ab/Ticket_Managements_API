using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Ticket_Management_API.Entities;

namespace Ticket_Management_API.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(20)]
        public string TicketNo { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        [Required]

        public string Priority {  get; set; }
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "OPEN";
        public Guid CreatedByUserId { get; set; }

        public Guid? AssignedToAgentId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
        [JsonIgnore]
        public Category? Category { get; set; }
        [JsonIgnore]
        public Users? CreatedByUser { get; set; }
        [JsonIgnore]
        public Users? AssignedAgent { get; set; }
        [JsonIgnore]

        public ICollection<TicketComment>? Comments { get; set; }
        [JsonIgnore]
        public ICollection<TicketStatusHistory>? StatusHistories { get; set; }

    }
}

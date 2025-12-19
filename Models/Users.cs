using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using Ticket_Management_API.Models;

namespace Ticket_Management_API.Entities
{
    public class Users
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Ticket> ?CreatedTickets {  get; set; }
        public ICollection<Ticket>? AssignedTickets { get; set; }

    }
}

using Ticket_Management_API.Entities;

namespace Ticket_Management_API.IRepository
{
    public interface IUserRepository
    {
        Task<Users?> GetByEmailAsync(string email);
        Task<Users?> GetByIdAsync(Guid id);
        Task AddAsync(Users user);
        Task SaveAsync();
    }
}

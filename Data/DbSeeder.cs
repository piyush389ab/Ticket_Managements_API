
using Microsoft.EntityFrameworkCore;
using Ticket_Management_API.Data;
using Ticket_Management_API.Entities;

namespace HelpDeskLite.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (!await context.Users.AnyAsync(x => x.Email == "admin@helpdesk.com"))
            {
                context.Users.Add(new Users
                {
                    Id = Guid.NewGuid(),
                    Name = "Admin",
                    Email = "admin@helpdesk.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "Admin"
                });
            }

            if (!await context.Users.AnyAsync(x => x.Email == "agent1@helpdesk.com"))
            {
                context.Users.Add(new Users
                {
                    Id = Guid.NewGuid(),
                    Name = "Ravi",
                    Email = "agent1@helpdesk.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Agent@123"),
                    Role = "Agent"
                });
            }

            if (!await context.Users.AnyAsync(x => x.Email == "agent2@helpdesk.com"))
            {
                context.Users.Add(new Users
                {
                    Id = Guid.NewGuid(),
                    Name = "Agent Two",
                    Email = "agent2@helpdesk.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Agent@123"),
                    Role = "Agent"
                });
            }

            await context.SaveChangesAsync();
        }
    }
}

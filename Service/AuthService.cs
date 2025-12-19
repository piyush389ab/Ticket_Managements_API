
using HelpDeskLite.API.Repositories;
using Ticket_Management_API.Entities;
using Ticket_Management_API.Helper;
using Ticket_Management_API.IRepository;
using Ticket_Management_API.IService;
using static Ticket_Management_API.DTO.AuthDto;

namespace HelpDeskLite.API.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly JwtHelper _jwt;

        public AuthService(IUserRepository userRepo, JwtHelper jwt)
        {
            _userRepo = userRepo;
            _jwt = jwt;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            // Email already exists
            if (await _userRepo.GetByEmailAsync(dto.Email) != null)
                throw new Exception("Email already exists");

            // Password strength rule
            if (dto.Password.Length < 8 ||
                !dto.Password.Any(char.IsUpper) ||
                !dto.Password.Any(char.IsDigit))
            {
                throw new Exception("Password must be 8 chars, 1 uppercase, 1 number");
            }

            var user = new Users
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "User",
                  IsActive = true,              
                CreatedAt = DateTime.UtcNow
            };

            await _userRepo.AddAsync(user);
            await _userRepo.SaveAsync();
        }


        public async Task<LoginresponceDto> LoginAsync(LoginDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email)
                ?? throw new Exception("Invalid email");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid password");

            var token = _jwt.GenerateToken(user);

            return new LoginresponceDto
            {
                Token = token,
                Role = user.Role
            };
        }

    }
}

using static Ticket_Management_API.DTO.AuthDto;

namespace Ticket_Management_API.IService
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<LoginresponceDto> LoginAsync(LoginDto dto);

    }
}

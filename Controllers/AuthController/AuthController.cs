
using HelpDeskLite.API.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Ticket_Management_API.IService;
using static Ticket_Management_API.DTO.AuthDto;

namespace HelpDeskLite.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .First().ErrorMessage;

                return BadRequest(new
                {
                    success = false,
                    message = error
                });
            }

            try
            {
                await _authService.RegisterAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = "Registration successful"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                var token = await _authService.LoginAsync(dto);

                return Ok(new
                {
                    success = true,
                    token
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new   
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                success = true,
                data = new
                {
                    Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
                    Email = User.FindFirstValue(ClaimTypes.Email),
                    Role = User.FindFirstValue(ClaimTypes.Role)
                }
            });
        }
    }
}

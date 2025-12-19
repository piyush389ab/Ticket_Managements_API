using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_API.DTO
{
    public class AuthDto
    {
        public class RegisterDto
        {
            [Required(ErrorMessage = "Name is required")]
            public string Name { get; set; }
            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Invalid email format")]
            public string Email { get; set; }
            [Required(ErrorMessage = "Password is required")]
            public string Password { get; set; } 
        }


        public class LoginDto
        {
            public string Email { get; set; } 
            public string Password { get; set; } 
        }
        public class LoginresponceDto
        {
            public string Token { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;

        }
    }
}

using Microsoft.AspNetCore.Mvc;
using WebApi.Services;

namespace WebApi.Controllers
{
    public class AuthController : CommonController
    {
        private readonly ITokenService _tokenService;

        // Hardcoded users for learning purposes - a real app would check a user store / ASP.NET Identity.
        private static readonly Dictionary<string, (string Password, string Role)> Users = new()
        {
            ["admin"] = ("admin123", "Admin"),
            ["user"] = ("user123", "User"),
        };

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            if (!Users.TryGetValue(request.Username, out var user) || user.Password != request.Password)
            {
                return Unauthorized();
            }

            var token = _tokenService.CreateToken(request.Username, user.Role);
            return Ok(new { token });
        }
    }

    public record LoginRequest(string Username, string Password);
}

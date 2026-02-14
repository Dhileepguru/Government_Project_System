using GovernmentWebAPI.Models;
using GovernmentWebAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GovernmentWebAPI.Dto;
namespace GovernmentWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext; 
        private readonly AuthService _authService;

        public AuthController(ApplicationDbContext context, AuthService authService)
        {
            dbContext = context;
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest login)
        {
            // DB-la user-ah check pandrom
            var user = dbContext.Users.FirstOrDefault(u => u.UserName == login.Username && u.PasswordHash == login.Password);

            if (user != null)
            {
                var token = _authService.GenerateToken(user);
                return Ok(new { Token = token, Role = user.UserRole });
            }

            return Unauthorized("Invalid Credentials!");
        }
    }
}

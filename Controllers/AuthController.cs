using BookAPI.DTOs.Users;
using BookAPI.Models.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Interfaces.Users.IAuthRepositories _repo;
        public AuthController(Interfaces.Users.IAuthRepositories repo)
        {
            _repo = repo;
        }

        [HttpPost("register")]

        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            try
            {
                if (await _repo.UserExistingAsync(req.Username))
                {
                    return BadRequest("Username already exists.");
                }
                var user = new User
                {
                    Username = req.Username,
                    PasswordHash = req.Password,
                    FullName = req.FullName ?? string.Empty
                };

                await _repo.RegisterAsync(user);

                return Ok(new
                {
                    Message = "User registered successfully",
                    UserId = user.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            try
            {
                var user = await _repo.GetUserByUsernameAsync(req.Username);
                if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                {
                    return Unauthorized("Invalid username or password.");
                }
                return Ok(new
                {
                    Message = "Login successful",
                    UserId = user.Id,
                    Username = user.Username
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}

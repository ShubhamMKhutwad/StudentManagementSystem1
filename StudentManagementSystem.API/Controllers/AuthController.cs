using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Core.Interfaces;

namespace StudentManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var token = await _authService.AuthenticateAsync(loginDto.Username, loginDto.Password);
                _logger.LogInformation("User {Username} logged in", loginDto.Username);
                return Ok(new { Token = token, Message = "Login successful" });
            }
            catch (UnauthorizedAccessException)
            {
                _logger.LogWarning("Failed login for {Username}", loginDto.Username);
                return Unauthorized(new { Message = "Invalid username or password" });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                await _authService.RegisterUserAsync(registerDto.Username, registerDto.Password, registerDto.Role);
                _logger.LogInformation("New user registered: {Username}", registerDto.Username);
                return Ok(new { Message = "User registered successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
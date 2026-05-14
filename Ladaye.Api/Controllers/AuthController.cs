using Microsoft.AspNetCore.Mvc;
using Ladaye.Api.Data;
using Ladaye.Api.DTOs;
using Ladaye.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Ladaye.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // Register a new user
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(RegisterRequest request)
        {
            // Check if email already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (existingUser != null)
            {
                return BadRequest("Email already exists.");
            }

            // Create new user
            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Role = request.Role,

                // Temporary plain text password
                // Later we will hash passwords securely
                PasswordHash = request.Password
            };

            // Save user
            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return Ok(user);
        }

        // Login user
        [HttpPost("login")]
        public async Task<ActionResult<string>> Login(LoginRequest request)
        {
            // Find user by email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            // Check if user exists
            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            // Check password
            if (user.PasswordHash != request.Password)
            {
                return Unauthorized("Invalid email or password.");
            }

            // Temporary success response
            return Ok("Login successful.");
        }
    }
}
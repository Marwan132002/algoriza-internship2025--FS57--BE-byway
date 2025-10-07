using System;
using System.Linq;
using System.Threading.Tasks;
using Bachend.Data;
using Bachend.Models.Entities;
using Bachend.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bachend.Models.Enums;
using Bachend.Models.Requests;
using Bachend.Services;
using System.Security.Cryptography;

namespace Bachend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IJwtTokenService _tokenService;
        private readonly IEmailSender _emailSender;

        public AuthController(ApplicationDbContext db, IJwtTokenService tokenService, IEmailSender emailSender)
        {
            _db = db;
            _tokenService = tokenService;
            _emailSender = emailSender;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Identifier) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Identifier and password are required.");
            }

            Bachend.Models.Entities.User? user = null;

            // Try identifier as Guid Id
            if (Guid.TryParse(request.Identifier, out var userId))
            {
                user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            }

            // Otherwise, treat as email
            if (user is null)
            {
                var identifierLower = request.Identifier.Trim().ToLowerInvariant();
                user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == identifierLower);
            }

            if (user is null)
            {
                return Unauthorized("Invalid credentials.");
            }

            var hashed = PasswordHasher.Hash(request.Password);
            if (!string.Equals(user.PasswordHash, hashed, StringComparison.Ordinal))
            {
                return Unauthorized("Invalid credentials.");
            }

            // Optional role enforcement
            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                var requestedRole = request.Role.Trim();
                if (requestedRole.Equals("Admin", StringComparison.OrdinalIgnoreCase) && user.Role != UserRole.Admin)
                {
                    return Unauthorized("Role mismatch: Admin required.");
                }
                if (requestedRole.Equals("User", StringComparison.OrdinalIgnoreCase) && user.Role != UserRole.User)
                {
                    return Unauthorized("Role mismatch: User required.");
                }
            }

            var token = _tokenService.CreateToken(user);
            var refresh = await IssueRefreshToken(user.Id);
            return Ok(new { user.Id, user.Email, user.Name, role = user.Role.ToString(), token, refreshToken = refresh.Token, refreshExpiresAt = refresh.ExpiresAt });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] string? refreshToken)
        {
            // Revoke provided refresh token (if given)
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                var existing = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == refreshToken);
                if (existing != null && existing.RevokedAt == null)
                {
                    existing.RevokedAt = DateTime.UtcNow;
                    await _db.SaveChangesAsync();
                }
            }
            return Ok(new { message = "Logged out successfully." });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest("Email, Password and Name are required.");
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var exists = await _db.Users.AnyAsync(u => u.Email.ToLower() == email);
            if (exists)
            {
                return Conflict("Email already registered.");
            }

            var user = new Bachend.Models.Entities.User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = PasswordHasher.Hash(request.Password),
                Name = request.Name.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // send welcome email (best-effort)
            try
            {
                await _emailSender.SendAsync(user.Email, "Welcome to Byway!", $"<p>Welcome aboard, {user.Name}! 🎉 Your learning journey starts here. Let's grow your skills together 🎓</p>");
            }
            catch { }

            var token = _tokenService.CreateToken(user);
            var refresh = await IssueRefreshToken(user.Id);
            return Ok(new { message = "Registered successfully.", user.Id, user.Email, user.Name, role = user.Role.ToString(), token, refreshToken = refresh.Token, refreshExpiresAt = refresh.ExpiresAt, redirect = "/" });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) return BadRequest("refreshToken is required");
            var existing = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == refreshToken);
            if (existing == null || !existing.IsActive) return Unauthorized("Invalid refresh token");

            // rotate token
            existing.RevokedAt = DateTime.UtcNow;
            var user = await _db.Users.FindAsync(existing.UserId);
            if (user == null) return Unauthorized();
            var token = _tokenService.CreateToken(user);
            var newRefresh = await IssueRefreshToken(user.Id, existing.Token);
            await _db.SaveChangesAsync();
            return Ok(new { token, refreshToken = newRefresh.Token, refreshExpiresAt = newRefresh.ExpiresAt });
        }

        private async Task<Bachend.Models.Entities.RefreshToken> IssueRefreshToken(Guid userId, string? replacedBy = null)
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var token = Convert.ToBase64String(randomBytes);
            var expiresDays = int.Parse(HttpContext.RequestServices.GetRequiredService<IConfiguration>()?["Jwt:RefreshExpiresDays"] ?? "14");
            var refresh = new Bachend.Models.Entities.RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(expiresDays),
                CreatedAt = DateTime.UtcNow,
                ReplacedByToken = replacedBy
            };
            _db.RefreshTokens.Add(refresh);
            await _db.SaveChangesAsync();
            return refresh;
        }

        [HttpGet("user")]
        public async Task<IActionResult> CurrentUser([FromQuery] string idOrEmail)
        {
            if (string.IsNullOrWhiteSpace(idOrEmail)) return BadRequest("idOrEmail is required.");

            Models.Entities.User? user = null;
            if (Guid.TryParse(idOrEmail, out var uid))
            {
                user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == uid);
            }
            if (user == null)
            {
                var email = idOrEmail.Trim().ToLowerInvariant();
                user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email.ToLower() == email);
            }
            if (user == null) return NotFound();

            return Ok(new { user.Id, user.Email, user.Name, user.Role, user.CreatedAt });
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.ConfirmPassword))
            {
                return BadRequest("All fields are required.");
            }
            if (!request.Password.Equals(request.ConfirmPassword))
            {
                return BadRequest("Passwords do not match.");
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var username = request.Username.Trim();
            var emailExists = await _db.Users.AnyAsync(u => u.Email.ToLower() == email);
            if (emailExists) return Conflict("Email already registered.");
            var usernameExists = await _db.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower());
            if (usernameExists) return Conflict("Username already taken.");

            var user = new Bachend.Models.Entities.User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Username = username,
                Email = email,
                PasswordHash = PasswordHasher.Hash(request.Password),
                Name = $"{request.FirstName.Trim()} {request.LastName.Trim()}",
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // Auto-login/redirect hint for frontend
            return Ok(new
            {
                message = $"Welcome aboard, {user.Name}! 🎉 Your learning journey starts here, Let's grow your skills together 🎓",
                user = new { user.Id, user.Email, user.Name, role = user.Role.ToString() },
                redirect = "/" // frontend can redirect to home page
            });
        }
    }
}



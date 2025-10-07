using System;
using System.Threading.Tasks;
using Bachend.Data;
using Bachend.Models.Entities;
using Bachend.Models.Enums;
using Bachend.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Bachend.Services;

public interface IDatabaseSeeder
{
    Task SeedAsync();
}

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _config;

    public DatabaseSeeder(ApplicationDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task SeedAsync()
    {
        var email = _config["AdminSeed:Email"];
        var username = _config["AdminSeed:Username"];
        var firstName = _config["AdminSeed:FirstName"];
        var lastName = _config["AdminSeed:LastName"];
        var password = _config["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var exists = await _db.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower());
        if (exists) return;

        var admin = new User
        {
            Id = Guid.NewGuid(),
            FirstName = firstName ?? "System",
            LastName = lastName ?? "Admin",
            Username = username,
            Email = email.ToLower(),
            PasswordHash = PasswordHasher.Hash(password!),
            Name = $"{firstName} {lastName}".Trim(),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(admin);
        await _db.SaveChangesAsync();
    }
}



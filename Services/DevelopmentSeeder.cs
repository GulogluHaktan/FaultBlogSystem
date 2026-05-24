using FaultBlogSystem.Data;
using FaultBlogSystem.Enums;
using FaultBlogSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FaultBlogSystem.Services;

public class DevelopmentSeeder(
    ApplicationDbContext dbContext,
    IPasswordHasher<User> passwordHasher,
    IHostEnvironment environment)
{
    public async Task SeedAsync()
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        await dbContext.Database.MigrateAsync();

        await AddUserIfMissingAsync("admin", "admin@test.com", "Admin123!", UserRole.Admin);
        await AddUserIfMissingAsync("moderator", "moderator@test.com", "Moderator123!", UserRole.Moderator);
        await AddUserIfMissingAsync("user", "user@test.com", "User123!", UserRole.User);

        await dbContext.SaveChangesAsync();
    }

    private async Task AddUserIfMissingAsync(string userName, string email, string password, UserRole role)
    {
        if (await dbContext.Users.AnyAsync(user => user.Email == email))
        {
            return;
        }

        var user = new User
        {
            UserName = userName,
            Email = email,
            Role = role,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);
        dbContext.Users.Add(user);
    }
}

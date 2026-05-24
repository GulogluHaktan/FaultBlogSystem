using System.Security.Claims;
using FaultBlogSystem.Data;
using FaultBlogSystem.Enums;
using FaultBlogSystem.Models;
using FaultBlogSystem.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FaultBlogSystem.Services;

public class AuthService(ApplicationDbContext dbContext, IPasswordHasher<User> passwordHasher)
{
    public async Task<(User? User, string? Error)> RegisterAsync(RegisterViewModel model)
    {
        var email = model.Email.Trim();
        var userName = model.UserName.Trim();

        if (await dbContext.Users.AnyAsync(user => user.Email == email))
        {
            return (null, "Bu e-posta adresi zaten kullanılıyor.");
        }

        if (await dbContext.Users.AnyAsync(user => user.UserName == userName))
        {
            return (null, "Bu kullanıcı adı zaten kullanılıyor.");
        }

        var user = new User
        {
            Email = email,
            UserName = userName,
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        user.PasswordHash = passwordHasher.HashPassword(user, model.Password);
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        return (user, null);
    }

    public async Task<User?> ValidateCredentialsAsync(LoginViewModel model)
    {
        var login = model.Login.Trim();
        var user = await dbContext.Users.SingleOrDefaultAsync(item =>
            item.Email == login || item.UserName == login);

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, model.Password);
            await dbContext.SaveChangesAsync();
        }

        return user;
    }

    public ClaimsPrincipal CreatePrincipal(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }
}

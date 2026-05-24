using FaultBlogSystem.Data;
using FaultBlogSystem.Enums;
using FaultBlogSystem.Models;
using FaultBlogSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FaultBlogSystem.Services;

public class UserManagementService(ApplicationDbContext dbContext)
{
    public Task<List<User>> GetAllAsync() =>
        dbContext.Users.AsNoTracking().OrderByDescending(user => user.IsActive).ThenBy(user => user.UserName).ToListAsync();

    public Task<User?> GetByIdAsync(int id) =>
        dbContext.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Id == id);

    public async Task<(bool Success, string? Error)> UpdateAsync(AdminUserEditViewModel model, int currentAdminId)
    {
        var user = await dbContext.Users.SingleOrDefaultAsync(item => item.Id == model.Id);
        if (user is null)
        {
            return (false, "Kullanıcı bulunamadı.");
        }

        if (await dbContext.Users.AnyAsync(item => item.Id != user.Id && item.Email == model.Email.Trim()))
        {
            return (false, "Bu e-posta adresi zaten kullanılıyor.");
        }

        if (await dbContext.Users.AnyAsync(item => item.Id != user.Id && item.UserName == model.UserName.Trim()))
        {
            return (false, "Bu kullanıcı adı zaten kullanılıyor.");
        }

        if (user.Id == currentAdminId && user.Role == UserRole.Admin && model.Role != UserRole.Admin)
        {
            return (false, "Kendi admin rolünüzü düşüremezsiniz.");
        }

        if (user.Role == UserRole.Admin && model.Role != UserRole.Admin &&
            await dbContext.Users.CountAsync(item => item.Role == UserRole.Admin && item.IsActive) <= 1)
        {
            return (false, "Sistemde en az bir aktif admin kalmalıdır.");
        }

        user.UserName = model.UserName.Trim();
        user.Email = model.Email.Trim();
        user.Role = model.Role;
        await dbContext.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeactivateAsync(int id, int currentAdminId)
    {
        var user = await dbContext.Users.SingleOrDefaultAsync(item => item.Id == id);
        if (user is null)
        {
            return (false, "Kullanıcı bulunamadı.");
        }

        if (user.Id == currentAdminId)
        {
            return (false, "Kendi hesabınızı pasifleştiremezsiniz.");
        }

        if (user.Role == UserRole.Admin &&
            await dbContext.Users.CountAsync(item => item.Role == UserRole.Admin && item.IsActive) <= 1)
        {
            return (false, "Son aktif admin pasifleştirilemez.");
        }

        user.IsActive = false;
        user.DeactivatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();
        return (true, null);
    }
}

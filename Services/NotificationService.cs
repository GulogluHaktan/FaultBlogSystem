using FaultBlogSystem.Data;
using FaultBlogSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FaultBlogSystem.Services;

public class NotificationService(ApplicationDbContext dbContext)
{
    public Task<List<Notification>> GetLatestAsync(int userId, int take = 8) =>
        dbContext.Notifications
            .AsNoTracking()
            .Where(notification => notification.UserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .Take(take)
            .ToListAsync();

    public Task<int> GetUnreadCountAsync(int userId) =>
        dbContext.Notifications.CountAsync(notification => notification.UserId == userId && !notification.IsRead);

    public async Task<bool> MarkReadAsync(int id, int userId)
    {
        var notification = await dbContext.Notifications
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        if (notification is null)
        {
            return false;
        }

        notification.IsRead = true;
        await dbContext.SaveChangesAsync();
        return true;
    }
}

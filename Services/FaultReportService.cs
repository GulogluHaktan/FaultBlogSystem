using FaultBlogSystem.Data;
using FaultBlogSystem.Enums;
using FaultBlogSystem.Models;
using FaultBlogSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FaultBlogSystem.Services;

public class FaultReportService(ApplicationDbContext dbContext)
{
    public Task<List<FaultReport>> GetVisibleAsync(int userId, bool isStaff)
    {
        var query = dbContext.FaultReports
            .AsNoTracking()
            .Include(report => report.CreatedByUser)
            .OrderByDescending(report => report.OpenedAt)
            .AsQueryable();

        if (!isStaff)
        {
            query = query.Where(report => report.CreatedByUserId == userId);
        }

        return query.ToListAsync();
    }

    public Task<FaultReport?> GetAccessibleAsync(int id, int userId, bool isStaff) =>
        dbContext.FaultReports
            .AsNoTracking()
            .Include(report => report.CreatedByUser)
            .SingleOrDefaultAsync(report => report.Id == id &&
                (isStaff || report.CreatedByUserId == userId));

    public async Task<FaultReport> CreateAsync(FaultReportCreateViewModel model, int userId)
    {
        var report = new FaultReport
        {
            Title = model.Title.Trim(),
            ProblemDescription = model.ProblemDescription.Trim(),
            EstimatedPartsText = NormalizeParts(model.EstimatedPartsText),
            CreatedByUserId = userId,
            Status = FaultStatus.Open,
            OpenedAt = DateTime.UtcNow
        };

        dbContext.FaultReports.Add(report);
        await dbContext.SaveChangesAsync();
        return report;
    }

    public async Task<(bool Success, string? Error)> CloseAsync(int id)
    {
        var report = await dbContext.FaultReports.SingleOrDefaultAsync(item => item.Id == id);
        if (report is null)
        {
            return (false, "Arıza kaydı bulunamadı.");
        }

        if (report.Status == FaultStatus.Closed)
        {
            return (false, "Bu arıza kaydı zaten kapatılmış.");
        }

        report.Status = FaultStatus.Closed;
        report.ClosedAt = DateTime.UtcNow;
        dbContext.Notifications.Add(new Notification
        {
            UserId = report.CreatedByUserId,
            Title = "Arıza kaydınız kapatıldı",
            Content = $"Açmış olduğunuz '{report.Title}' başlıklı arıza kaydı çözüldü olarak işaretlendi.",
            CreatedAt = DateTime.UtcNow
        });
        await dbContext.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var report = await dbContext.FaultReports.FindAsync(id);
        if (report is null)
        {
            return false;
        }

        dbContext.FaultReports.Remove(report);
        await dbContext.SaveChangesAsync();
        return true;
    }

    private static string NormalizeParts(string? input) =>
        string.Join(", ", (input ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.CurrentCultureIgnoreCase));
}

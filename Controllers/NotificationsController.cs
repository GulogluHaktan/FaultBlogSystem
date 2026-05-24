using FaultBlogSystem.Extensions;
using FaultBlogSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultBlogSystem.Controllers;

[Authorize]
public class NotificationsController(NotificationService notificationService) : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        if (!await notificationService.MarkReadAsync(id, User.GetUserId()))
        {
            return NotFound();
        }

        return RedirectToAction("Index", "FaultReports");
    }
}

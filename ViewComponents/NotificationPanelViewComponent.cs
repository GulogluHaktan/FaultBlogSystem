using FaultBlogSystem.Extensions;
using FaultBlogSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FaultBlogSystem.ViewComponents;

public class NotificationPanelViewComponent(NotificationService notificationService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.GetUserId();
        var notifications = await notificationService.GetLatestAsync(userId);
        ViewBag.UnreadCount = await notificationService.GetUnreadCountAsync(userId);
        return View(notifications);
    }
}

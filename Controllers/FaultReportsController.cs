using FaultBlogSystem.Extensions;
using FaultBlogSystem.Services;
using FaultBlogSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultBlogSystem.Controllers;

[Authorize]
public class FaultReportsController(FaultReportService faultReportService) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await faultReportService.GetVisibleAsync(User.GetUserId(), User.IsStaff()));

    public async Task<IActionResult> Details(int id)
    {
        var report = await faultReportService.GetAccessibleAsync(id, User.GetUserId(), User.IsStaff());
        return report is null ? NotFound() : View(report);
    }

    public IActionResult Create() => View(new FaultReportCreateViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FaultReportCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var report = await faultReportService.CreateAsync(model, User.GetUserId());
        TempData["Message"] = "Arıza bildiriminiz oluşturuldu.";
        return RedirectToAction(nameof(Details), new { id = report.Id });
    }

    [HttpPost, Authorize(Roles = "Moderator,Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id)
    {
        var (success, error) = await faultReportService.CloseAsync(id);
        TempData[success ? "Message" : "Error"] = success ? "Arıza kaydı kapatıldı." : error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await faultReportService.DeleteAsync(id))
        {
            return NotFound();
        }

        TempData["Message"] = "Arıza kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }
}

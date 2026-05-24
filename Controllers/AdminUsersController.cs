using FaultBlogSystem.Extensions;
using FaultBlogSystem.Services;
using FaultBlogSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultBlogSystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminUsersController(UserManagementService userManagementService) : Controller
{
    public async Task<IActionResult> Index() => View(await userManagementService.GetAllAsync());

    public async Task<IActionResult> Edit(int id)
    {
        var user = await userManagementService.GetByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return View(new AdminUserEditViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminUserEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, error) = await userManagementService.UpdateAsync(model, User.GetUserId());
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }

        TempData["Message"] = "Kullanıcı bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var (success, error) = await userManagementService.DeactivateAsync(id, User.GetUserId());
        TempData[success ? "Message" : "Error"] = success ? "Kullanıcı pasifleştirildi." : error;
        return RedirectToAction(nameof(Index));
    }
}

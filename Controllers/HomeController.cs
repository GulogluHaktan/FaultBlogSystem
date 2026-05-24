using System.Diagnostics;
using FaultBlogSystem.Models;
using FaultBlogSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FaultBlogSystem.Controllers;

public class HomeController(BlogService blogService) : Controller
{
    public async Task<IActionResult> Index() => View(await blogService.GetRecentAsync(6));

    public IActionResult AccessDenied() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}

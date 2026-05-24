using FaultBlogSystem.Extensions;
using FaultBlogSystem.Services;
using FaultBlogSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultBlogSystem.Controllers;

public class BlogsController(BlogService blogService) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index() => View(await blogService.GetRecentAsync());

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var blog = await blogService.GetDetailsAsync(id);
        return blog is null ? NotFound() : View(new BlogDetailsViewModel { Blog = blog });
    }

    [Authorize]
    public IActionResult Create() => View(new BlogCreateViewModel());

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BlogCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var blog = await blogService.CreateAsync(model, User.GetUserId());
        TempData["Message"] = "Blog yazısı yayınlandı.";
        return RedirectToAction(nameof(Details), new { id = blog.Id });
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Comment(int id, [Bind(Prefix = "Comment")] BlogCommentViewModel comment)
    {
        if (!ModelState.IsValid)
        {
            var blog = await blogService.GetDetailsAsync(id);
            return blog is null
                ? NotFound()
                : View("Details", new BlogDetailsViewModel { Blog = blog, Comment = comment });
        }

        if (!await blogService.AddCommentAsync(id, comment, User.GetUserId()))
        {
            return NotFound();
        }

        TempData["Message"] = "Yorumunuz eklendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, Authorize(Roles = "Moderator,Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await blogService.DeleteAsync(id))
        {
            return NotFound();
        }

        TempData["Message"] = "Blog yazısı silindi.";
        return RedirectToAction(nameof(Index));
    }
}

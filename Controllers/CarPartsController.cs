using FaultBlogSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultBlogSystem.Controllers;

[Authorize]
public class CarPartsController(CarPartService carPartService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Search(string? term) =>
        Json(await carPartService.SearchAsync(term));
}

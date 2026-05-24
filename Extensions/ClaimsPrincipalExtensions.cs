using System.Security.Claims;
using FaultBlogSystem.Enums;

namespace FaultBlogSystem.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : 0;
    }

    public static bool IsStaff(this ClaimsPrincipal principal) =>
        principal.IsInRole(UserRole.Moderator.ToString()) || principal.IsInRole(UserRole.Admin.ToString());
}

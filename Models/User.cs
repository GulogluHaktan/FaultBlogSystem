using System.ComponentModel.DataAnnotations;
using FaultBlogSystem.Enums;

namespace FaultBlogSystem.Models;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(50, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public DateTime? DeactivatedAt { get; set; }

    public ICollection<FaultReport> FaultReports { get; set; } = [];
    public ICollection<Blog> Blogs { get; set; } = [];
    public ICollection<BlogResponse> BlogResponses { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}

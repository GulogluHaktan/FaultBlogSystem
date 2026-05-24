using System.ComponentModel.DataAnnotations;

namespace FaultBlogSystem.Models;

public class Notification
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Content { get; set; } = string.Empty;

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

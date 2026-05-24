using System.ComponentModel.DataAnnotations;

namespace FaultBlogSystem.Models;

public class BlogResponse
{
    public int Id { get; set; }

    [Required, StringLength(1500)]
    public string Content { get; set; } = string.Empty;

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int BlogId { get; set; }

    public Blog Blog { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

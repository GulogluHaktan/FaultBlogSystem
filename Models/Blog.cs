using System.ComponentModel.DataAnnotations;

namespace FaultBlogSystem.Models;

public class Blog
{
    public int Id { get; set; }

    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(8000)]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CreatedByUserId { get; set; }

    public User CreatedByUser { get; set; } = null!;

    public ICollection<BlogResponse> BlogResponses { get; set; } = [];
}

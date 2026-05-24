using System.ComponentModel.DataAnnotations;
using FaultBlogSystem.Models;

namespace FaultBlogSystem.ViewModels;

public class BlogCreateViewModel
{
    [Required, StringLength(180), Display(Name = "Başlık")]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(8000), Display(Name = "İçerik")]
    public string Content { get; set; } = string.Empty;
}

public class BlogCommentViewModel
{
    [Required, StringLength(1500), Display(Name = "Yorumunuz")]
    public string Content { get; set; } = string.Empty;
}

public class BlogDetailsViewModel
{
    public Blog Blog { get; set; } = null!;
    public BlogCommentViewModel Comment { get; set; } = new();
}

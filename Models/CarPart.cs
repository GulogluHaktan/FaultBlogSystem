using System.ComponentModel.DataAnnotations;

namespace FaultBlogSystem.Models;

public class CarPart
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string PartName { get; set; } = string.Empty;
}

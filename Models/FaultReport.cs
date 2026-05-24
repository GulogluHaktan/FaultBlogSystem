using System.ComponentModel.DataAnnotations;
using FaultBlogSystem.Enums;

namespace FaultBlogSystem.Models;

public class FaultReport
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string ProblemDescription { get; set; } = string.Empty;

    [StringLength(500)]
    public string EstimatedPartsText { get; set; } = string.Empty;

    public FaultStatus Status { get; set; } = FaultStatus.Open;

    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ClosedAt { get; set; }

    public int CreatedByUserId { get; set; }

    public User CreatedByUser { get; set; } = null!;
}

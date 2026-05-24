using System.ComponentModel.DataAnnotations;

namespace FaultBlogSystem.ViewModels;

public class FaultReportCreateViewModel
{
    [Required, StringLength(150), Display(Name = "Arıza başlığı")]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000), Display(Name = "Gözlemlenen problemler")]
    public string ProblemDescription { get; set; } = string.Empty;

    [StringLength(500), Display(Name = "Tahmin edilen parcalar")]
    public string EstimatedPartsText { get; set; } = string.Empty;
}

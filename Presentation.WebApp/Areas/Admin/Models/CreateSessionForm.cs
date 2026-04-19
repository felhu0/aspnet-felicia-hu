using System.ComponentModel.DataAnnotations;

namespace Presentation.WebApp.Areas.Admin.Models;

public class CreateSessionForm
{
    [Display(Name = "Title")]
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = null!;

    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Instructor")]
    [Required(ErrorMessage = "Instructor is required.")]
    public string Instructor { get; set; } = null!;

    [Display(Name = "Category")]
    public string? Category { get; set; }

    [Display(Name = "Date")]
    [Required(ErrorMessage = "Date is required.")]
    public DateTime Date { get; set; }

    [Display(Name = "Start Time")]
    [Required(ErrorMessage = "Start time is required.")]
    public TimeOnly StartTime { get; set; }

    [Display(Name = "End Time")]
    [Required(ErrorMessage = "End time is required.")]
    public TimeOnly EndTime { get; set; }

    [Display(Name = "Max Capacity")]
    [Range(1, 100, ErrorMessage = "Capacity must be at least 1.")]
    public int MaxCapacity { get; set; }
}

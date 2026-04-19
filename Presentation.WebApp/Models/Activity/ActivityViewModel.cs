namespace Presentation.WebApp.Models.Activity;

public class ActivityViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string? Instructor { get; set; }
    public string? Category { get; set; }
}

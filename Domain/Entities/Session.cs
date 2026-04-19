using Domain.Exceptions;

namespace Domain.Entities;

public class Session
{
    public int Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public string Instructor { get; private set; } = null!;
    public string? Category { get; private set; }
    public DateOnly Date { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public int MaxCapacity { get; private set; }
    public DateTime Created { get; private set; }

    public ICollection<Booking> Bookings { get; private set; } = [];

    private Session() { }

    public Session(
        string title,
        string? description,
        string instructor,
        string? category,
        DateOnly date,
        TimeOnly startTime,
        TimeOnly endTime,
        int maxCapacity)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidSessionException("Title is required.");

        Title = title;
        Description = description;
        Instructor = instructor;
        Category = category;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        MaxCapacity = maxCapacity;
        Created = DateTime.UtcNow;
    }
}

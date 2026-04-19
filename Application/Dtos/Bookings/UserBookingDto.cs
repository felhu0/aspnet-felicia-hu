namespace Application.Dtos.Bookings;

public class UserBookingDto
{
    public int BookingId { get; set; }
    public int SessionId { get; set; }
    public string Title { get; set; } = null!;
    public string Instructor { get; set; } = null!;
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public DateTime BookedAt { get; set; }
}

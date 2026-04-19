namespace Application.Dtos.Bookings;

public class BookingDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public int SessionId { get; set; }
    public DateTime Created { get; set; }
}

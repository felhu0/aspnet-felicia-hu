using Domain.Exceptions;

namespace Domain.Entities;

public class Booking
{
    public int Id { get; private set; }
    public string UserId { get; private set; } = null!;
    public int SessionId { get; private set; }
    public Session Session { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private Booking() { }

    public Booking(string userId, int sessionId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidBookingException("User id is required.");

        if (sessionId <= 0)
            throw new InvalidBookingException("Session id must be greater than zero.");

        UserId = userId.Trim();
        SessionId = sessionId;
        CreatedAt = DateTime.UtcNow;
    }
}

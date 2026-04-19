using Domain.Entities;
using Domain.Exceptions;

namespace Tests.Unit.Entities;

public class BookingTests
{
    [Fact]
    public void Constructor_ShouldSetProperties_WhenInputIsValid()
    {
        // Arrange
        var userId = "user-1";
        var sessionId = 5;

        // Act
        var booking = new Booking(userId, sessionId);

        // Assert
        Assert.Equal(userId, booking.UserId);
        Assert.Equal(sessionId, booking.SessionId);
        Assert.True(booking.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_ShouldTrimUserId()
    {
        // Act
        var booking = new Booking("  user-1  ", 2);

        // Assert
        Assert.Equal("user-1", booking.UserId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowInvalidBookingException_WhenUserIdIsInvalid(string? userId)
    {
        // Act & Assert
        Assert.Throws<InvalidBookingException>(() => new Booking(userId!, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Constructor_ShouldThrowInvalidBookingException_WhenSessionIdIsInvalid(int sessionId)
    {
        // Act & Assert
        Assert.Throws<InvalidBookingException>(() => new Booking("user-1", sessionId));
    }
}
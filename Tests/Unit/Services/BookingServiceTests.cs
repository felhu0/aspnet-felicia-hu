using Application.Abstractions.Repositories.Bookings;
using Application.Abstractions.Repositories.Sessions;
using Application.Dtos.Bookings;
using Domain.Entities;
using Infrastructure.Services;
using Moq;

namespace Tests.Unit.Services;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookingRepositoryMock;
    private readonly Mock<ISessionRepository> _sessionRepositoryMock;
    private readonly BookingService _sut;

    public BookingServiceTests()
    {
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _sessionRepositoryMock = new Mock<ISessionRepository>();

        _sut = new BookingService(
            _bookingRepositoryMock.Object,
            _sessionRepositoryMock.Object);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public async Task CreateBookingAsync_ShouldReturnFailure_WhenUserIdIsInvalid(string? userId)
    {
        var result = await _sut.CreateBookingAsync(userId!, 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("Booking.UserId", result.Error.code);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldReturnFailure_WhenSessionDoesNotExist()
    {
        _sessionRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Session?)null);

        var result = await _sut.CreateBookingAsync("user-1", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("Booking.SessionNotFound", result.Error.code);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldReturnFailure_WhenBookingAlreadyExists()
    {
        var session = CreateSession();

        _sessionRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(session);

        _bookingRepositoryMock
            .Setup(x => x.ExistsAsync("user-1", 1))
            .ReturnsAsync(true);

        var result = await _sut.CreateBookingAsync("user-1", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("Booking.Exists", result.Error.code);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldReturnFailure_WhenSessionIsFull()
    {
        var session = CreateSession(maxCapacity: 2);

        _sessionRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(session);

        _bookingRepositoryMock
            .Setup(x => x.ExistsAsync("user-1", 1))
            .ReturnsAsync(false);

        _bookingRepositoryMock
            .Setup(x => x.CountBySessionAsync(1))
            .ReturnsAsync(2);

        var result = await _sut.CreateBookingAsync("user-1", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("Booking.Full", result.Error.code);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldReturnSuccess_WhenBookingIsCreated()
    {
        var session = CreateSession();

        _sessionRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(session);

        _bookingRepositoryMock
            .Setup(x => x.ExistsAsync("user-1", 1))
            .ReturnsAsync(false);

        _bookingRepositoryMock
            .Setup(x => x.CountBySessionAsync(1))
            .ReturnsAsync(0);

        var result = await _sut.CreateBookingAsync("user-1", 1);

        Assert.True(result.IsSuccess);

        _bookingRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Booking>()), Times.Once);
        _bookingRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task CancelBookingAsync_ShouldReturnFailure_WhenUserIdIsInvalid(string? userId)
    {
        var result = await _sut.CancelBookingAsync(userId!, 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("Booking.UserId", result.Error.code);
    }

    [Fact]
    public async Task CancelBookingAsync_ShouldReturnFailure_WhenBookingDoesNotExist()
    {
        _bookingRepositoryMock
            .Setup(x => x.GetByUserAndSessionAsync("user-1", 1))
            .ReturnsAsync((Booking?)null);

        var result = await _sut.CancelBookingAsync("user-1", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("Booking.NotFound", result.Error.code);
    }

    [Fact]
    public async Task CancelBookingAsync_ShouldReturnSuccess_WhenBookingExists()
    {
        var booking = new Booking("user-1", 1);

        _bookingRepositoryMock
            .Setup(x => x.GetByUserAndSessionAsync("user-1", 1))
            .ReturnsAsync(booking);

        var result = await _sut.CancelBookingAsync("user-1", 1);

        Assert.True(result.IsSuccess);
        _bookingRepositoryMock.Verify(x => x.Remove(booking), Times.Once);
        _bookingRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetUserBookingsAsync_ShouldMapBookingsToDtos()
    {
        var session = CreateSession(
            title: "Yoga",
            instructor: "Anna");

        var booking = new Booking("user-1", 1);

        SetPrivateProperty(session, "Id", 1);
        SetPrivateProperty(booking, "Id", 10);
        SetPrivateProperty(booking, "Session", session);

        _bookingRepositoryMock
            .Setup(x => x.GetByUserAsync("user-1"))
            .ReturnsAsync(new List<Booking> { booking });

        var result = (await _sut.GetUserBookingsAsync("user-1")).ToList();

        Assert.Single(result);

        var dto = result[0];
        Assert.Equal(10, dto.BookingId);
        Assert.Equal(1, dto.SessionId);
        Assert.Equal("Yoga", dto.Title);
        Assert.Equal("Anna", dto.Instructor);
        Assert.Equal(session.Date, dto.Date);
        Assert.Equal(session.StartTime, dto.StartTime);
        Assert.Equal(session.EndTime, dto.EndTime);
        Assert.Equal(booking.CreatedAt, dto.BookedAt);
    }

    private static Session CreateSession(
        string title = "Testpass",
        string instructor = "Testinstruktör",
        string category = "Testkategori",
        int maxCapacity = 20)
    {
        return new Session(
            title,
            "Testbeskrivning",
            instructor,
            category,
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(10, 0),
            new TimeOnly(11, 0),
            maxCapacity);
    }

    private static void SetPrivateProperty<T>(T obj, string propertyName, object? value)
    {
        var property = typeof(T).GetProperty(propertyName);
        property!.SetValue(obj, value);
    }
}
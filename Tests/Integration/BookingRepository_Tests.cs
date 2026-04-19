using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Tests.Integration;

public class BookingRepository_Tests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly PersistenceContext _context;
    private readonly BookingRepository _sut;

    public BookingRepository_Tests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<PersistenceContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new PersistenceContext(options);
        _context.Database.EnsureCreated();

        _sut = new BookingRepository(_context);
    }
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task AddAsync_ShouldSaveEntity()
    {
        // Arrange
        var session = new Session(
            "Yoga pass",
            "Testbeskrivning",
            "Anna Andersson",
            "Yoga",
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(10, 0),
            new TimeOnly(11, 0),
            20
        );

        _context.Set<Session>().Add(session);
        await _context.SaveChangesAsync();

        var booking = new Booking("user-1", session.Id);

        // Act
        await _sut.AddAsync(booking);
        await _sut.SaveChangesAsync();

        // Assert
        var saved = await _context.Set<Booking>()
            .FirstOrDefaultAsync(x => x.UserId == "user-1" && x.SessionId == session.Id);

        Assert.NotNull(saved);
    }

    [Fact]
    public async Task CountBySessionAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var session1 = new Session(
            "Yoga",
            "Beskrivning",
            "Anna",
            "Yoga",
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(10, 0),
            new TimeOnly(11, 0),
            20
        );

        var session2 = new Session(
            "HIIT",
            "Beskrivning",
            "Erik",
            "Cardio",
            DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
            new TimeOnly(12, 0),
            new TimeOnly(13, 0),
            25
        );

        _context.Set<Session>().AddRange(session1, session2);
        await _context.SaveChangesAsync();

        _context.Set<Booking>().AddRange(
            new Booking("user-1", session1.Id),
            new Booking("user-2", session1.Id),
            new Booking("user-3", session2.Id)
        );

        await _context.SaveChangesAsync();

        // Act
        var result = await _sut.CountBySessionAsync(session1.Id);

        // Assert
        Assert.Equal(2, result);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnTrue_WhenBookingExists()
    {
        // Arrange
        var session = new Session(
            "Spin",
            "Testbeskrivning",
            "Lisa",
            "Cardio",
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(9, 0),
            new TimeOnly(10, 0),
            15
        );

        _context.Set<Session>().Add(session);
        await _context.SaveChangesAsync();

        var booking = new Booking("user-1", session.Id);
        _context.Set<Booking>().Add(booking);
        await _context.SaveChangesAsync();

        // Act
        var result = await _sut.ExistsAsync("user-1", session.Id);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnFalse_WhenBookingDoesNotExist()
    {
        var result = await _sut.ExistsAsync("user-x", 999);

        Assert.False(result);
    }

    [Fact]
    public async Task GetByUserAndSessionAsync_ShouldReturnBooking_WhenFound()
    {
        // Arrange
        var session = new Session(
            "Yoga pass",
            "Testbeskrivning",
            "Anna Andersson",
            "Yoga",
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(10, 0),
            new TimeOnly(11, 0),
            20
        );

        _context.Set<Session>().Add(session);
        await _context.SaveChangesAsync();

        var booking = new Booking("user-1", session.Id);

        // Act
        await _sut.AddAsync(booking);
        await _sut.SaveChangesAsync();

        var result = await _sut.GetByUserAndSessionAsync("user-1", session.Id);

        Assert.NotNull(result);
        Assert.Equal("user-1", result!.UserId);
        Assert.Equal(session.Id, result.SessionId);
    }

    [Fact]
    public async Task GetByUserAndSessionAsync_ShouldReturnNull_WhenBookingDoesNotExist()
    {
        var result = await _sut.GetByUserAndSessionAsync("user-x", 5);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByUserAsync_ShouldReturnOnlyUsersBookings()
    {
        // Arrange
        var session1 = new Session(
            "Yoga",
            "Beskrivning",
            "Anna",
            "Yoga",
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(10, 0),
            new TimeOnly(11, 0),
            20
        );

        var session2 = new Session(
            "HIIT",
            "Beskrivning",
            "Erik",
            "Cardio",
            DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
            new TimeOnly(12, 0),
            new TimeOnly(13, 0),
            25
        );

        var session3 = new Session(
            "Pilates",
            "Beskrivning",
            "Lisa",
            "Strength",
            DateOnly.FromDateTime(DateTime.Today.AddDays(3)),
            new TimeOnly(14, 0),
            new TimeOnly(15, 0),
            15
        );

        _context.Set<Session>().AddRange(session1, session2, session3);
        await _context.SaveChangesAsync();

        var booking1 = new Booking("user-1", session1.Id);
        var booking2 = new Booking("user-1", session2.Id);
        var booking3 = new Booking("user-2", session3.Id);

        _context.Set<Booking>().AddRange(booking1, booking2, booking3);
        await _context.SaveChangesAsync();

        // Act
        var result = await _sut.GetByUserAsync("user-1");

        // Assert
        Assert.Equal(2, result.Count());
        Assert.All(result, x => Assert.Equal("user-1", x.UserId));
    }

}
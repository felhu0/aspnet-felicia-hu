using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Tests.Integration;

public class SessionRepository_Tests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly PersistenceContext _context;
    private readonly SessionRepository _sut;

    public SessionRepository_Tests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<PersistenceContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new PersistenceContext(options);
        _context.Database.EnsureCreated();

        _sut = new SessionRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task AddAsync_ShouldAddSession()
    {
        var session = CreateSession("Yoga");

        await _sut.AddAsync(session);
        await _sut.SaveChangesAsync();

        var saved = await _context.Set<Session>().FirstOrDefaultAsync();

        Assert.NotNull(saved);
        Assert.Equal("Yoga", saved!.Title);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnSession_WhenExists()
    {
        var session = CreateSession("Pilates");
        _context.Set<Session>().Add(session);
        await _context.SaveChangesAsync();

        var result = await _sut.GetByIdAsync(session.Id);

        Assert.NotNull(result);
        Assert.Equal("Pilates", result!.Title);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        var result = await _sut.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllSessions()
    {
        _context.Set<Session>().AddRange(
            CreateSession("Yoga"),
            CreateSession("HIIT"),
            CreateSession("Pilates")
        );

        await _context.SaveChangesAsync();

        var result = await _sut.GetAllAsync();

        Assert.Equal(3, result.Count());
    }

    [Fact]
    public async Task Remove_ShouldRemoveSession()
    {
        var session = CreateSession("Spin");
        _context.Set<Session>().Add(session);
        await _context.SaveChangesAsync();

        _sut.Remove(session);
        await _sut.SaveChangesAsync();

        var deleted = await _context.Set<Session>()
            .FirstOrDefaultAsync(x => x.Id == session.Id);

        Assert.Null(deleted);
    }

    private static Session CreateSession(string title)
    {
        return new Session(
            title,
            "Testbeskrivning",
            "Instruktör",
            "Kategori",
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(10, 0),
            new TimeOnly(11, 0),
            20
        );
    }
}
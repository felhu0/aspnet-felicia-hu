using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Tests.Integration;

public class MembershipsServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly PersistenceContext _context;
    private readonly MembershipsService _sut;

    public MembershipsServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<PersistenceContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new PersistenceContext(options);
        _context.Database.EnsureCreated();

        _sut = new MembershipsService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task CreateMembershipAsync_ShouldThrowArgumentNullException_WhenUserIdIsInvalid()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _sut.CreateMembershipAsync("", "standard"));
    }

    [Fact]
    public async Task CreateMembershipAsync_ShouldReturnFailure_WhenActiveMembershipAlreadyExists()
    {
        // Arrange
        var existingMembership = new Membership("user-1", "standard");
        _context.Memberships.Add(existingMembership);
        await _context.SaveChangesAsync();

        // Act
        var result = await _sut.CreateMembershipAsync("user-1", "premium");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Membership.Exists", result.Error.code);
        Assert.Equal("You already have an active membership", result.Error.message);
    }

    [Fact]
    public async Task CreateMembershipAsync_ShouldReturnFailure_WhenMembershipTypeIsInvalid()
    {
        // Act
        var result = await _sut.CreateMembershipAsync("user-1", "gold");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Membership.Invalid", result.Error.code);
    }

    [Fact]
    public async Task CreateMembershipAsync_ShouldReturnSuccess_WhenInputIsValid()
    {
        // Act
        var result = await _sut.CreateMembershipAsync("user-1", "standard");

        // Assert
        Assert.True(result.IsSuccess);

        var savedMembership = await _context.Memberships
            .FirstOrDefaultAsync(x => x.UserId == "user-1" && x.IsActive);

        Assert.NotNull(savedMembership);
        Assert.Equal("user-1", savedMembership!.UserId);
        Assert.Equal("standard", savedMembership.MembershipType);
        Assert.Equal(495.00m, savedMembership.Price);
        Assert.True(savedMembership.IsActive);
    }

    [Fact]
    public async Task GetMembershipAsync_ShouldReturnFailure_WhenUserIdIsInvalid()
    {
        // Act
        var result = await _sut.GetMembershipAsync("");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Membership.UserId", result.Error.code);
        Assert.Equal("User id is required", result.Error.message);
    }

    [Fact]
    public async Task GetMembershipAsync_ShouldReturnFailure_WhenNoActiveMembershipExists()
    {
        // Act
        var result = await _sut.GetMembershipAsync("user-1");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Membership.NotFound", result.Error.code);
        Assert.Equal("No active membership found", result.Error.message);
    }

    [Fact]
    public async Task GetMembershipAsync_ShouldReturnSuccess_WithMappedDto_WhenMembershipExists()
    {
        // Arrange
        var membership = new Membership("user-1", "premium");
        _context.Memberships.Add(membership);
        await _context.SaveChangesAsync();

        // Act
        var result = await _sut.GetMembershipAsync("user-1");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("user-1", result.Value.UserId);
        Assert.Equal("premium", result.Value.MembershipType);
        Assert.Equal(595.00m, result.Value.Price);
        Assert.True(result.Value.IsActive);
        Assert.Equal(membership.Created, result.Value.Created);
    }
}
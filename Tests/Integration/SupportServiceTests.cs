using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Tests.Integration;

public class SupportServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly PersistenceContext _context;
    private readonly SupportService _sut;

    public SupportServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<PersistenceContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new PersistenceContext(options);
        _context.Database.EnsureCreated();

        _sut = new SupportService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task CreateSupportRequestAsync_ShouldReturnSuccess_WhenDtoIsValid()
    {
        // Arrange
        var dto = new Application.Dtos.Support.CreateSupportDto
        {
            FirstName = "Felicia",
            LastName = "Andersson",
            Email = "felicia@test.se",
            Phone = "0701234567",
            Message = "Jag behöver hjälp med min bokning."
        };

        // Act
        var result = await _sut.CreateSupportRequestAsync(dto);

        // Assert
        Assert.True(result.IsSuccess);

        var savedRequest = await _context.Support.FirstOrDefaultAsync();

        Assert.NotNull(savedRequest);
        Assert.Equal("Felicia", savedRequest!.FirstName);
        Assert.Equal("Andersson", savedRequest.LastName);
        Assert.Equal("felicia@test.se", savedRequest.Email);
        Assert.Equal("0701234567", savedRequest.Phone);
        Assert.Equal("Jag behöver hjälp med min bokning.", savedRequest.Message);
    }

    [Fact]
    public async Task CreateSupportRequestAsync_ShouldReturnFailure_WhenFirstNameIsInvalid()
    {
        // Arrange
        var dto = new Application.Dtos.Support.CreateSupportDto
        {
            FirstName = "",
            LastName = "Andersson",
            Email = "felicia@test.se",
            Phone = "0701234567",
            Message = "Hej"
        };

        // Act
        var result = await _sut.CreateSupportRequestAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Support.InvalidRequest", result.Error.code);
        Assert.Equal("First name is required.", result.Error.message);
    }

    [Fact]
    public async Task CreateSupportRequestAsync_ShouldReturnFailure_WhenLastNameIsInvalid()
    {
        // Arrange
        var dto = new Application.Dtos.Support.CreateSupportDto
        {
            FirstName = "Felicia",
            LastName = "",
            Email = "felicia@test.se",
            Phone = "0701234567",
            Message = "Hej"
        };

        // Act
        var result = await _sut.CreateSupportRequestAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Support.InvalidRequest", result.Error.code);
        Assert.Equal("Last name is required.", result.Error.message);
    }

    [Fact]
    public async Task CreateSupportRequestAsync_ShouldReturnFailure_WhenEmailIsInvalid()
    {
        // Arrange
        var dto = new Application.Dtos.Support.CreateSupportDto
        {
            FirstName = "Felicia",
            LastName = "Andersson",
            Email = "",
            Phone = "0701234567",
            Message = "Hej"
        };

        // Act
        var result = await _sut.CreateSupportRequestAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Support.InvalidRequest", result.Error.code);
        Assert.Equal("Email is required.", result.Error.message);
    }

    [Fact]
    public async Task CreateSupportRequestAsync_ShouldReturnFailure_WhenPhoneIsInvalid()
    {
        // Arrange
        var dto = new Application.Dtos.Support.CreateSupportDto
        {
            FirstName = "Felicia",
            LastName = "Andersson",
            Email = "felicia@test.se",
            Phone = "",
            Message = "Hej"
        };

        // Act
        var result = await _sut.CreateSupportRequestAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Support.InvalidRequest", result.Error.code);
        Assert.Equal("Phone number is required.", result.Error.message);
    }
}
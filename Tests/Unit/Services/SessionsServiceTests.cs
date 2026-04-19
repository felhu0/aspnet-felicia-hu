using Application.Abstractions.Repositories.Sessions;
using Application.Dtos.Sessions;
using Domain.Entities;
using Infrastructure.Services;
using Moq;

namespace Tests.Unit.Services;

public class SessionsServiceTests
{
    private readonly Mock<ISessionRepository> _sessionRepositoryMock;
    private readonly SessionsService _sut;

    public SessionsServiceTests()
    {
        _sessionRepositoryMock = new Mock<ISessionRepository>();
        _sut = new SessionsService(_sessionRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateSessionAsync_ShouldReturnSuccess_WhenDtoIsValid()
    {
        // Arrange
        var dto = new CreateSessionDto
        {
            Title = "Yoga",
            Description = "Lugnt pass",
            Instructor = "Anna",
            Category = "Mindfulness",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(11, 0),
            MaxCapacity = 20
        };

        // Act
        var result = await _sut.CreateSessionAsync(dto);

        // Assert
        Assert.True(result.IsSuccess);
        _sessionRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Session>()), Times.Once);
        _sessionRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateSessionAsync_ShouldReturnFailure_WhenSessionIsInvalid()
    {
        // Arrange
        var dto = new CreateSessionDto
        {
            Title = "",
            Description = "Lugnt pass",
            Instructor = "Anna",
            Category = "Mindfulness",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(11, 0),
            MaxCapacity = 20
        };

        // Act
        var result = await _sut.CreateSessionAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Session.Invalid", result.Error.code);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedSessionDtos()
    {
        // Arrange
        var sessions = new List<Session>
        {
            CreateSession("Yoga", "Anna", "Mindfulness"),
            CreateSession("HIIT", "Erik", "Cardio")
        };

        SetPrivateProperty(sessions[0], "Id", 1);
        SetPrivateProperty(sessions[1], "Id", 2);

        _sessionRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(sessions);

        // Act
        var result = (await _sut.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Equal(1, result[0].Id);
        Assert.Equal("Yoga", result[0].Title);
        Assert.Equal("Anna", result[0].Instructor);

        Assert.Equal(2, result[1].Id);
        Assert.Equal("HIIT", result[1].Title);
        Assert.Equal("Erik", result[1].Instructor);
    }

    [Fact]
    public async Task DeleteSessionAsync_ShouldReturnFailure_WhenSessionDoesNotExist()
    {
        // Arrange
        _sessionRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Session?)null);

        // Act
        var result = await _sut.DeleteSessionAsync(1);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Session.NotFound", result.Error.code);
    }

    [Fact]
    public async Task DeleteSessionAsync_ShouldReturnSuccess_WhenSessionExists()
    {
        // Arrange
        var session = CreateSession("Yoga", "Anna", "Mindfulness");
        SetPrivateProperty(session, "Id", 1);

        _sessionRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(session);

        // Act
        var result = await _sut.DeleteSessionAsync(1);

        // Assert
        Assert.True(result.IsSuccess);
        _sessionRepositoryMock.Verify(x => x.Remove(session), Times.Once);
        _sessionRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    private static Session CreateSession(string title, string instructor, string category)
    {
        return new Session(
            title,
            "Testbeskrivning",
            instructor,
            category,
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(10, 0),
            new TimeOnly(11, 0),
            20
        );
    }

    private static void SetPrivateProperty<T>(T obj, string propertyName, object? value)
    {
        var property = typeof(T).GetProperty(propertyName);
        property!.SetValue(obj, value);
    }
}
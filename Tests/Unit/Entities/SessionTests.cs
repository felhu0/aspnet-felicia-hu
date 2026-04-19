using Domain.Entities;
using Domain.Exceptions;

namespace Tests.Unit.Entities;

public class SessionTests
{
    [Fact]
    public void Constructor_ShouldSetProperties_WhenInputIsValid()
    {
        // Arrange
        var title = "Yoga";
        var description = "Lugnt pass";
        var instructor = "Anna";
        var category = "Mindfulness";
        var date = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        var startTime = new TimeOnly(10, 0);
        var endTime = new TimeOnly(11, 0);
        var maxCapacity = 20;

        // Act
        var session = new Session(
            title,
            description,
            instructor,
            category,
            date,
            startTime,
            endTime,
            maxCapacity);

        // Assert
        Assert.Equal(title, session.Title);
        Assert.Equal(description, session.Description);
        Assert.Equal(instructor, session.Instructor);
        Assert.Equal(category, session.Category);
        Assert.Equal(date, session.Date);
        Assert.Equal(startTime, session.StartTime);
        Assert.Equal(endTime, session.EndTime);
        Assert.Equal(maxCapacity, session.MaxCapacity);
        Assert.True(session.Created <= DateTime.UtcNow);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowInvalidSessionException_WhenTitleIsInvalid(string? title)
    {
        // Act & Assert
        Assert.Throws<InvalidSessionException>(() => new Session(
            title!,
            "Beskrivning",
            "Anna",
            "Yoga",
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            new TimeOnly(10, 0),
            new TimeOnly(11, 0),
            20));
    }
}
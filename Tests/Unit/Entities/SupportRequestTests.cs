using Domain.Entities;
using Domain.Exceptions;

namespace Tests.Unit.Entities;

public class SupportRequestTests
{
    [Fact]
    public void Constructor_ShouldSetProperties_WhenInputIsValid()
    {
        // Arrange
        var firstName = "Felicia";
        var lastName = "Andersson";
        var email = "felicia@test.se";
        var phone = "0701234567";
        var message = "Jag behöver hjälp med min bokning.";

        // Act
        var supportRequest = new SupportRequest(
            firstName,
            lastName,
            email,
            phone,
            message);

        // Assert
        Assert.Equal(firstName, supportRequest.FirstName);
        Assert.Equal(lastName, supportRequest.LastName);
        Assert.Equal(email, supportRequest.Email);
        Assert.Equal(phone, supportRequest.Phone);
        Assert.Equal(message, supportRequest.Message);
        Assert.True(supportRequest.Created <= DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_ShouldAllowNullMessage()
    {
        // Act
        var supportRequest = new SupportRequest(
            "Felicia",
            "Andersson",
            "felicia@test.se",
            "0701234567",
            null);

        // Assert
        Assert.Null(supportRequest.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowInvalidSupportRequestException_WhenFirstNameIsInvalid(string? firstName)
    {
        // Act & Assert
        Assert.Throws<InvalidSupportRequestException>(() =>
            new SupportRequest(firstName!, "Andersson", "felicia@test.se", "0701234567", "Hej"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowInvalidSupportRequestException_WhenLastNameIsInvalid(string? lastName)
    {
        // Act & Assert
        Assert.Throws<InvalidSupportRequestException>(() =>
            new SupportRequest("Felicia", lastName!, "felicia@test.se", "0701234567", "Hej"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowInvalidSupportRequestException_WhenEmailIsInvalid(string? email)
    {
        // Act & Assert
        Assert.Throws<InvalidSupportRequestException>(() =>
            new SupportRequest("Felicia", "Andersson", email!, "0701234567", "Hej"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowInvalidSupportRequestException_WhenPhoneIsInvalid(string? phone)
    {
        // Act & Assert
        Assert.Throws<InvalidSupportRequestException>(() =>
            new SupportRequest("Felicia", "Andersson", "felicia@test.se", phone!, "Hej"));
    }
}
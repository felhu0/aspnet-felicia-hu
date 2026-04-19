using Domain.Entities;
using Domain.Exceptions;

namespace Tests.Unit.Entities;

public class MembershipTests
{
    [Fact]
    public void Constructor_ShouldSetProperties_ForStandardMembership()
    {
        // Arrange
        var userId = "user-1";
        var membershipType = "standard";

        // Act
        var membership = new Membership(userId, membershipType);

        // Assert
        Assert.Equal("user-1", membership.UserId);
        Assert.Equal("standard", membership.MembershipType);
        Assert.Equal(495.00m, membership.Price);
        Assert.True(membership.IsActive);
        Assert.True(membership.Created <= DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_ShouldSetProperties_ForPremiumMembership()
    {
        // Arrange
        var userId = "user-1";
        var membershipType = "premium";

        // Act
        var membership = new Membership(userId, membershipType);

        // Assert
        Assert.Equal("user-1", membership.UserId);
        Assert.Equal("premium", membership.MembershipType);
        Assert.Equal(595.00m, membership.Price);
        Assert.True(membership.IsActive);
    }

    [Theory]
    [InlineData("STANDARD")]
    [InlineData("Premium")]
    [InlineData(" premium ")]
    [InlineData(" standard ")]
    public void Constructor_ShouldNormalizeMembershipType(string membershipType)
    {
        // Act
        var membership = new Membership("user-1", membershipType);

        // Assert
        Assert.True(
            membership.MembershipType == "standard" ||
            membership.MembershipType == "premium");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowInvalidMembershipException_WhenUserIdIsInvalid(string? userId)
    {
        // Act & Assert
        Assert.Throws<InvalidMembershipException>(() => new Membership(userId!, "standard"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowInvalidMembershipException_WhenMembershipTypeIsInvalid(string? membershipType)
    {
        // Act & Assert
        Assert.Throws<InvalidMembershipException>(() => new Membership("user-1", membershipType!));
    }

    [Theory]
    [InlineData("gold")]
    [InlineData("silver")]
    [InlineData("basic")]
    [InlineData("vip")]
    public void Constructor_ShouldThrowInvalidMembershipException_WhenMembershipTypeIsNotSupported(string membershipType)
    {
        // Act & Assert
        Assert.Throws<InvalidMembershipException>(() => new Membership("user-1", membershipType));
    }
}
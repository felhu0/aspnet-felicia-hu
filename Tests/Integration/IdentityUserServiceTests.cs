using Application.Dtos.Results;
using Domain.Entities;
using Infrastructure.Identity.Models;
using Infrastructure.Identity.Services;
using Infrastructure.Persistence.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Tests.Integration;

public class IdentityUserServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly PersistenceContext _context;
    private readonly Mock<UserManager<AppUser>> _userManagerMock;
    private readonly Mock<RoleManager<IdentityRole>> _roleManagerMock;
    private readonly IdentityUserService _sut;

    public IdentityUserServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<PersistenceContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new PersistenceContext(options);
        _context.Database.EnsureCreated();

        _userManagerMock = CreateUserManagerMock();
        _roleManagerMock = CreateRoleManagerMock();

        _sut = new IdentityUserService(
            _userManagerMock.Object,
            _roleManagerMock.Object,
            _context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task GetUserDetailsAsync_ShouldThrowArgumentException_WhenUserIdIsInvalid(string? userId)
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(() => _sut.GetUserDetailsAsync(userId!));
    }

    [Fact]
    public async Task GetUserDetailsAsync_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync((AppUser?)null);

        var result = await _sut.GetUserDetailsAsync("user-1");

        Assert.False(result.Succeeded);
        Assert.Equal(UserErrorType.NotFound, result.ErrorType);
        Assert.Null(result.Details);
    }

    [Fact]
    public async Task GetUserDetailsAsync_ShouldReturnUserDetails_WhenUserExists()
    {
        var user = AppUser.Create(
            email: "user@test.se",
            emailConfirmed: true,
            firstName: "Felicia",
            lastName: "Andersson",
            imageUrl: "img.jpg");

        user.Id = "user-1";
        user.PhoneNumber = "0701234567";

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        var result = await _sut.GetUserDetailsAsync("user-1");

        Assert.True(result.Succeeded);
        Assert.Equal("user-1", result.UserId);
        Assert.NotNull(result.Details);
        Assert.Equal("user-1", result.Details!.UserId);
        Assert.Equal("user@test.se", result.Details.Email);
        Assert.Equal("Felicia", result.Details.FirstName);
        Assert.Equal("Andersson", result.Details.LastName);
        Assert.Equal("0701234567", result.Details.PhoneNumber);
        Assert.Equal("img.jpg", result.Details.ImageUrl);
    }

    [Fact]
    public async Task UpdateUserDetailsAsync_ShouldThrowArgumentNullException_WhenUserDetailsIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.UpdateUserDetailsAsync(null!));
    }

    [Fact]
    public async Task UpdateUserDetailsAsync_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        var userDetails = new UserDetails(
            "user-1",
            "user@test.se",
            "Felicia",
            "Andersson",
            "0701234567",
            "img.jpg");

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync((AppUser?)null);

        var result = await _sut.UpdateUserDetailsAsync(userDetails);

        Assert.False(result.Succeeded);
        Assert.Equal(UserErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task UpdateUserDetailsAsync_ShouldReturnOk_WhenUpdateSucceeds()
    {
        var user = AppUser.Create("user@test.se");
        user.Id = "user-1";

        var userDetails = new UserDetails(
            "user-1",
            "user@test.se",
            "Felicia",
            "Andersson",
            "0701234567",
            "img.jpg");

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.UpdateAsync(It.IsAny<AppUser>()))
            .ReturnsAsync(IdentityResult.Success);

        var result = await _sut.UpdateUserDetailsAsync(userDetails);

        Assert.True(result.Succeeded);

        _userManagerMock.Verify(x => x.UpdateAsync(It.Is<AppUser>(u =>
            u.FirstName == "Felicia" &&
            u.LastName == "Andersson" &&
            u.PhoneNumber == "0701234567" &&
            u.ImageUrl == "img.jpg")), Times.Once);
    }

    [Fact]
    public async Task UpdateUserDetailsAsync_ShouldReturnFailed_WhenUpdateFails()
    {
        var user = AppUser.Create("user@test.se");
        user.Id = "user-1";

        var userDetails = new UserDetails(
            "user-1",
            "user@test.se",
            "Felicia",
            "Andersson",
            "0701234567",
            "img.jpg");

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.UpdateAsync(It.IsAny<AppUser>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError
            {
                Description = "Unable to save changes"
            }));

        var result = await _sut.UpdateUserDetailsAsync(userDetails);

        Assert.False(result.Succeeded);
        Assert.Equal(UserErrorType.Error, result.ErrorType);
        Assert.Equal("Unable to save changes", result.ErrorMessage);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task DeleteUserAsync_ShouldThrowArgumentNullException_WhenUserIdIsInvalid(string? userId)
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(() => _sut.DeleteUserAsync(userId!));
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync((AppUser?)null);

        var result = await _sut.DeleteUserAsync("user-1");

        Assert.False(result.Succeeded);
        Assert.Equal(UserErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldRemoveMembershipAndDeleteUser_WhenMembershipExists()
    {
        var user = AppUser.Create("user@test.se");
        user.Id = "user-1";

        var membership = new Membership("user-1", "standard");
        _context.Memberships.Add(membership);
        await _context.SaveChangesAsync();

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.DeleteAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        var result = await _sut.DeleteUserAsync("user-1");

        Assert.True(result.Succeeded);

        var savedMembership = await _context.Memberships
            .FirstOrDefaultAsync(x => x.UserId == "user-1");

        Assert.Null(savedMembership);
        _userManagerMock.Verify(x => x.DeleteAsync(user), Times.Once);
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldDeleteUser_WhenMembershipDoesNotExist()
    {
        var user = AppUser.Create("user@test.se");
        user.Id = "user-1";

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.DeleteAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        var result = await _sut.DeleteUserAsync("user-1");

        Assert.True(result.Succeeded);
        _userManagerMock.Verify(x => x.DeleteAsync(user), Times.Once);
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldReturnFailed_WhenDeleteFails()
    {
        var user = AppUser.Create("user@test.se");
        user.Id = "user-1";

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.DeleteAsync(user))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError
            {
                Description = "Unable to save changes"
            }));

        var result = await _sut.DeleteUserAsync("user-1");

        Assert.False(result.Succeeded);
        Assert.Equal(UserErrorType.Error, result.ErrorType);
        Assert.Equal("Unable to save changes", result.ErrorMessage);
    }

    private static Mock<UserManager<AppUser>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<AppUser>>();

        return new Mock<UserManager<AppUser>>(
            store.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!);
    }

    private static Mock<RoleManager<IdentityRole>> CreateRoleManagerMock()
    {
        var store = new Mock<IRoleStore<IdentityRole>>();

        return new Mock<RoleManager<IdentityRole>>(
            store.Object,
            null!,
            null!,
            null!,
            null!);
    }
}
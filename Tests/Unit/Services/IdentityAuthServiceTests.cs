using Infrastructure.Identity.Models;
using Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using MockQueryable;
using Moq;

namespace Tests.Unit.Services;

public class IdentityAuthServiceTests
{
    private readonly Mock<UserManager<AppUser>> _userManagerMock;
    private readonly Mock<SignInManager<AppUser>> _signInManagerMock;
    private readonly Mock<RoleManager<IdentityRole>> _roleManagerMock;
    private readonly IdentityAuthService _sut;

    public IdentityAuthServiceTests()
    {
        _userManagerMock = CreateUserManagerMock();
        _signInManagerMock = CreateSignInManagerMock(_userManagerMock.Object);
        _roleManagerMock = CreateRoleManagerMock();

        _sut = new IdentityAuthService(
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _roleManagerMock.Object);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task UserExistsAsync_ShouldThrowArgumentNullException_WhenEmailIsInvalid(string? email)
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.UserExistsAsync(email!));
    }

    [Fact]
    public async Task UserExistsAsync_ShouldReturnAlreadyExists_WhenUserExists()
    {
        // Arrange
        SetupUsers(new List<AppUser>
        {
            AppUser.Create("user@test.se")
        });

        // Act
        var result = await _sut.UserExistsAsync("user@test.se");

        // Assert
        Assert.True(result.Succeded);
    }

    [Fact]
    public async Task UserExistsAsync_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        SetupUsers(new List<AppUser>
        {
            AppUser.Create("other@test.se")
        });

        // Act
        var result = await _sut.UserExistsAsync("user@test.se");

        // Assert
        Assert.False(result.Succeded);
    }

    [Theory]
    [InlineData(null, "Password123!")]
    [InlineData("", "Password123!")]
    [InlineData(" ", "Password123!")]
    public async Task CreateUserAsync_ShouldThrowArgumentNullException_WhenEmailIsInvalid(string? email, string password)
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.CreateUserAsync(email!, password));
    }

    [Theory]
    [InlineData("user@test.se", null)]
    [InlineData("user@test.se", "")]
    [InlineData("user@test.se", " ")]
    public async Task CreateUserAsync_ShouldThrowArgumentNullException_WhenPasswordIsInvalid(string email, string? password)
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.CreateUserAsync(email, password!));
    }

    [Fact]
    public async Task CreateUserAsync_ShouldReturnFailed_WhenUserAlreadyExists()
    {
        // Arrange
        SetupUsers(new List<AppUser>
        {
            AppUser.Create("user@test.se")
        });

        // Act
        var result = await _sut.CreateUserAsync("user@test.se", "Password123!");

        // Assert
        Assert.False(result.Succeded);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldReturnOk_WhenUserIsCreated()
    {
        // Arrange
        SetupUsers(new List<AppUser>());

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<AppUser>(), "Password123!"))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _sut.CreateUserAsync("user@test.se", "Password123!");

        // Assert
        Assert.True(result.Succeded);
        _userManagerMock.Verify(x => x.CreateAsync(It.IsAny<AppUser>(), "Password123!"), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldReturnFailed_WhenCreateAsyncFails()
    {
        // Arrange
        SetupUsers(new List<AppUser>());

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<AppUser>(), "Password123!"))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Create failed" }));

        // Act
        var result = await _sut.CreateUserAsync("user@test.se", "Password123!");

        // Assert
        Assert.False(result.Succeded);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldAddRole_WhenRoleExists()
    {
        // Arrange
        SetupUsers(new List<AppUser>());

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<AppUser>(), "Password123!"))
            .ReturnsAsync(IdentityResult.Success);

        _roleManagerMock
            .Setup(x => x.RoleExistsAsync("Admin"))
            .ReturnsAsync(true);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(It.IsAny<AppUser>(), "Admin"))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _sut.CreateUserAsync("user@test.se", "Password123!", "Admin");

        // Assert
        Assert.True(result.Succeded);
        _userManagerMock.Verify(x => x.AddToRoleAsync(It.IsAny<AppUser>(), "Admin"), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldNotAddRole_WhenRoleDoesNotExist()
    {
        // Arrange
        SetupUsers(new List<AppUser>());

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<AppUser>(), "Password123!"))
            .ReturnsAsync(IdentityResult.Success);

        _roleManagerMock
            .Setup(x => x.RoleExistsAsync("Admin"))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.CreateUserAsync("user@test.se", "Password123!", "Admin");

        // Assert
        Assert.True(result.Succeded);
        _userManagerMock.Verify(x => x.AddToRoleAsync(It.IsAny<AppUser>(), "Admin"), Times.Never);
    }

    [Theory]
    [InlineData(null, "Password123!")]
    [InlineData("", "Password123!")]
    [InlineData(" ", "Password123!")]
    public async Task LoginUserAsync_ShouldThrowArgumentNullException_WhenEmailIsInvalid(string? email, string password)
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.LoginUserAsync(email!, password));
    }

    [Theory]
    [InlineData("user@test.se", null)]
    [InlineData("user@test.se", "")]
    [InlineData("user@test.se", " ")]
    public async Task LoginUserAsync_ShouldThrowArgumentNullException_WhenPasswordIsInvalid(string email, string? password)
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.LoginUserAsync(email, password!));
    }

    [Fact]
    public async Task LoginUserAsync_ShouldReturnFailed_WhenUserDoesNotExist()
    {
        // Arrange
        SetupUsers(new List<AppUser>());

        // Act
        var result = await _sut.LoginUserAsync("user@test.se", "Password123!");

        // Assert
        Assert.False(result.Succeded);
    }

    [Fact]
    public async Task LoginUserAsync_ShouldReturnFailed_WhenUserIsLockedOut()
    {
        // Arrange
        SetupUsers(new List<AppUser>
        {
            AppUser.Create("user@test.se")
        });

        _signInManagerMock
            .Setup(x => x.PasswordSignInAsync("user@test.se", "Password123!", false, false))
            .ReturnsAsync(SignInResult.LockedOut);

        // Act
        var result = await _sut.LoginUserAsync("user@test.se", "Password123!");

        // Assert
        Assert.False(result.Succeded);
    }

    [Fact]
    public async Task LoginUserAsync_ShouldReturnFailed_WhenUserIsNotAllowed()
    {
        // Arrange
        SetupUsers(new List<AppUser>
        {
            AppUser.Create("user@test.se")
        });

        _signInManagerMock
            .Setup(x => x.PasswordSignInAsync("user@test.se", "Password123!", false, false))
            .ReturnsAsync(SignInResult.NotAllowed);

        // Act
        var result = await _sut.LoginUserAsync("user@test.se", "Password123!");

        // Assert
        Assert.False(result.Succeded);
    }

    [Fact]
    public async Task LoginUserAsync_ShouldReturnFailed_WhenPasswordIsWrong()
    {
        // Arrange
        SetupUsers(new List<AppUser>
        {
            AppUser.Create("user@test.se")
        });

        _signInManagerMock
            .Setup(x => x.PasswordSignInAsync("user@test.se", "Password123!", false, false))
            .ReturnsAsync(SignInResult.Failed);

        // Act
        var result = await _sut.LoginUserAsync("user@test.se", "Password123!");

        // Assert
        Assert.False(result.Succeded);
    }

    [Fact]
    public async Task LoginUserAsync_ShouldReturnOk_WhenLoginSucceeds()
    {
        // Arrange
        SetupUsers(new List<AppUser>
        {
            AppUser.Create("user@test.se")
        });

        _signInManagerMock
            .Setup(x => x.PasswordSignInAsync("user@test.se", "Password123!", false, false))
            .ReturnsAsync(SignInResult.Success);

        // Act
        var result = await _sut.LoginUserAsync("user@test.se", "Password123!");

        // Assert
        Assert.True(result.Succeded);
    }

    [Fact]
    public async Task LogoutUserAsync_ShouldCallSignOutAsync()
    {
        // Arrange
        _signInManagerMock
            .Setup(x => x.SignOutAsync())
            .Returns(Task.CompletedTask);

        // Act
        await _sut.LogoutUserAsync();

        // Assert
        _signInManagerMock.Verify(x => x.SignOutAsync(), Times.Once);
    }

    private void SetupUsers(List<AppUser> users)
    {
        var mockUsers = MockQueryableExtensions.BuildMock<AppUser>(users);
        _userManagerMock.Setup(x => x.Users).Returns(mockUsers);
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

    private static Mock<SignInManager<AppUser>> CreateSignInManagerMock(UserManager<AppUser> userManager)
    {
        var contextAccessor = new Mock<IHttpContextAccessor>();
        var claimsFactory = new Mock<IUserClaimsPrincipalFactory<AppUser>>();

        return new Mock<SignInManager<AppUser>>(
            userManager,
            contextAccessor.Object,
            claimsFactory.Object,
            null!,
            null!,
            null!,
            null!);
    }
}
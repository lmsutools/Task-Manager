using FluentAssertions;
using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IPasswordHasher> _hasherMock = new();
    private readonly Mock<IJwtTokenGenerator> _jwtMock = new();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = new UserService(_userRepoMock.Object, _hasherMock.Object, _jwtMock.Object);
        _hasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed_password");
        _jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("jwt_token");
    }

    [Fact]
    public async Task RegisterAsync_ReturnsAuthResponse_WhenValid()
    {
        var dto = new RegisterUserDto("testuser", "test@example.com", "Password1!");
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _userRepoMock.Setup(r => r.GetByUsernameAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _userRepoMock.Setup(r => r.CreateAsync(It.IsAny<User>())).ReturnsAsync((User u) => u);

        var result = await _sut.RegisterAsync(dto);

        result.Should().NotBeNull();
        result.Token.Should().Be("jwt_token");
        result.User.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task RegisterAsync_ThrowsConflictException_WhenEmailExists()
    {
        var dto = new RegisterUserDto("user2", "existing@example.com", "Password1!");
        var existingUser = new User { Id = Guid.NewGuid(), Email = "existing@example.com", Username = "existing" };
        _userRepoMock.Setup(r => r.GetByEmailAsync("existing@example.com")).ReturnsAsync(existingUser);

        var act = async () => await _sut.RegisterAsync(dto);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task RegisterAsync_ThrowsValidationException_WhenEmailInvalid()
    {
        var dto = new RegisterUserDto("user", "not-an-email", "Password1!");

        var act = async () => await _sut.RegisterAsync(dto);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(ex => ex.Errors.Any(e => e.Contains("Email")));
    }

    [Fact]
    public async Task RegisterAsync_ThrowsValidationException_WhenPasswordTooShort()
    {
        var dto = new RegisterUserDto("user", "test@example.com", "abc");

        var act = async () => await _sut.RegisterAsync(dto);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(ex => ex.Errors.Any(e => e.Contains("Password")));
    }

    [Fact]
    public async Task LoginAsync_ReturnsAuthResponse_WhenCredentialsValid()
    {
        var dto = new LoginDto("test@example.com", "correctpassword");
        var user = new User { Id = Guid.NewGuid(), Email = "test@example.com", Username = "testuser", PasswordHash = "hashed", CreatedAt = DateTime.UtcNow };
        _userRepoMock.Setup(r => r.GetByEmailAsync("test@example.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("correctpassword", "hashed")).Returns(true);

        var result = await _sut.LoginAsync(dto);

        result.Token.Should().Be("jwt_token");
        result.User.Email.Should().Be("test@example.com");
    }

    [Fact]
    public async Task LoginAsync_ThrowsUnauthorizedException_WhenUserNotFound()
    {
        var dto = new LoginDto("nobody@example.com", "pass");
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var act = async () => await _sut.LoginAsync(dto);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task LoginAsync_ThrowsUnauthorizedException_WhenPasswordWrong()
    {
        var dto = new LoginDto("test@example.com", "wrongpassword");
        var user = new User { Id = Guid.NewGuid(), Email = "test@example.com", Username = "u", PasswordHash = "hashed", CreatedAt = DateTime.UtcNow };
        _userRepoMock.Setup(r => r.GetByEmailAsync("test@example.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("wrongpassword", "hashed")).Returns(false);

        var act = async () => await _sut.LoginAsync(dto);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task GetProfileAsync_ReturnsUser_WhenExists()
    {
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Username = "testuser", Email = "test@example.com", CreatedAt = DateTime.UtcNow };
        _userRepoMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);

        var result = await _sut.GetProfileAsync(userId);

        result.Should().NotBeNull();
        result!.Id.Should().Be(userId);
    }

    [Fact]
    public async Task GetProfileAsync_ReturnsNull_WhenNotFound()
    {
        _userRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((User?)null);

        var result = await _sut.GetProfileAsync(Guid.NewGuid());

        result.Should().BeNull();
    }
}

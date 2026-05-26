using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManager.API.Controllers;
using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;

namespace TaskManager.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IUserService> _serviceMock = new();
    private readonly AuthController _sut;
    private readonly Guid _userId = Guid.NewGuid();

    public AuthControllerTests()
    {
        _sut = new AuthController(_serviceMock.Object);
    }

    private void SetAuthenticatedUser()
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, _userId.ToString()) };
        var identity = new ClaimsIdentity(claims, "Test");
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    [Fact]
    public async Task Register_ReturnsOk_WhenValid()
    {
        var dto = new RegisterUserDto("newuser", "new@example.com", "Password1!");
        var response = new AuthResponseDto("token123", new UserResponseDto(Guid.NewGuid(), "newuser", "new@example.com", DateTime.UtcNow));
        _serviceMock.Setup(s => s.RegisterAsync(dto)).ReturnsAsync(response);

        var result = await _sut.Register(dto);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenValidationFails()
    {
        var dto = new RegisterUserDto("", "bad", "x");
        _serviceMock.Setup(s => s.RegisterAsync(dto))
            .ThrowsAsync(new ValidationException(["Username is required.", "Email is not valid."]));

        var result = await _sut.Register(dto);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenEmailTaken()
    {
        var dto = new RegisterUserDto("user", "taken@example.com", "Password1!");
        _serviceMock.Setup(s => s.RegisterAsync(dto))
            .ThrowsAsync(new ConflictException("Email is already registered."));

        var result = await _sut.Register(dto);

        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task Login_ReturnsOk_WhenValid()
    {
        var dto = new LoginDto("user@example.com", "correct");
        var response = new AuthResponseDto("token", new UserResponseDto(Guid.NewGuid(), "user", "user@example.com", DateTime.UtcNow));
        _serviceMock.Setup(s => s.LoginAsync(dto)).ReturnsAsync(response);

        var result = await _sut.Login(dto);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenInvalidCredentials()
    {
        var dto = new LoginDto("user@example.com", "wrong");
        _serviceMock.Setup(s => s.LoginAsync(dto))
            .ThrowsAsync(new UnauthorizedException("Invalid email or password."));

        var result = await _sut.Login(dto);

        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Login_ReturnsBadRequest_WhenValidationFails()
    {
        var dto = new LoginDto("", "");
        _serviceMock.Setup(s => s.LoginAsync(dto))
            .ThrowsAsync(new ValidationException(["Email is required."]));

        var result = await _sut.Login(dto);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task GetProfile_ReturnsOk_WhenUserExists()
    {
        SetAuthenticatedUser();
        var profile = new UserResponseDto(_userId, "testuser", "test@example.com", DateTime.UtcNow);
        _serviceMock.Setup(s => s.GetProfileAsync(_userId)).ReturnsAsync(profile);

        var result = await _sut.GetProfile();

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(profile);
    }

    [Fact]
    public async Task GetProfile_ReturnsNotFound_WhenUserMissing()
    {
        SetAuthenticatedUser();
        _serviceMock.Setup(s => s.GetProfileAsync(_userId)).ReturnsAsync((UserResponseDto?)null);

        var result = await _sut.GetProfile();

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public void PublicEndpoint_ReturnsOk()
    {
        var result = _sut.PublicEndpoint();
        result.Should().BeOfType<OkObjectResult>();
    }
}

using FluentAssertions;
using TaskManager.Application.DTOs;
using TaskManager.Application.Validators;

namespace TaskManager.Tests.Validators;

public class UserValidatorTests
{
    [Fact]
    public void Validate_Register_ReturnsNoErrors_WhenValid()
    {
        var dto = new RegisterUserDto("johndoe", "john@example.com", "SecurePass123");
        var errors = UserValidator.Validate(dto).ToList();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_Register_ReturnsError_WhenUsernameEmpty()
    {
        var dto = new RegisterUserDto("", "john@example.com", "SecurePass123");
        var errors = UserValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("Username"));
    }

    [Fact]
    public void Validate_Register_ReturnsError_WhenUsernameTooShort()
    {
        var dto = new RegisterUserDto("ab", "john@example.com", "SecurePass123");
        var errors = UserValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("Username"));
    }

    [Fact]
    public void Validate_Register_ReturnsError_WhenEmailInvalid()
    {
        var dto = new RegisterUserDto("johndoe", "not-an-email", "SecurePass123");
        var errors = UserValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("Email"));
    }

    [Fact]
    public void Validate_Register_ReturnsError_WhenPasswordTooShort()
    {
        var dto = new RegisterUserDto("johndoe", "john@example.com", "abc");
        var errors = UserValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("Password"));
    }

    [Fact]
    public void Validate_Login_ReturnsNoErrors_WhenValid()
    {
        var dto = new LoginDto("john@example.com", "password");
        var errors = UserValidator.Validate(dto).ToList();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_Login_ReturnsError_WhenEmailEmpty()
    {
        var dto = new LoginDto("", "password");
        var errors = UserValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("Email"));
    }

    [Fact]
    public void Validate_Login_ReturnsError_WhenPasswordEmpty()
    {
        var dto = new LoginDto("john@example.com", "");
        var errors = UserValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("Password"));
    }
}

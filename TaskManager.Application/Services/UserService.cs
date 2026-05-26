using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Validators;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services;

public class UserService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IUserService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto)
    {
        var errors = UserValidator.Validate(dto).ToList();
        if (errors.Count > 0)
            throw new ValidationException(errors);

        var existing = await userRepository.GetByEmailAsync(dto.Email);
        if (existing is not null)
            throw new ConflictException("Email is already registered.");

        var existingUsername = await userRepository.GetByUsernameAsync(dto.Username);
        if (existingUsername is not null)
            throw new ConflictException("Username is already taken.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = dto.Username.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(dto.Password),
            CreatedAt = DateTime.UtcNow
        };

        var created = await userRepository.CreateAsync(user);
        var token = jwtTokenGenerator.GenerateToken(created);
        return new AuthResponseDto(token, MapToDto(created));
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var errors = UserValidator.Validate(dto).ToList();
        if (errors.Count > 0)
            throw new ValidationException(errors);

        var user = await userRepository.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
        if (user is null || !passwordHasher.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        var token = jwtTokenGenerator.GenerateToken(user);
        return new AuthResponseDto(token, MapToDto(user));
    }

    public async Task<UserResponseDto?> GetProfileAsync(Guid userId)
    {
        var user = await userRepository.GetByIdAsync(userId);
        return user is null ? null : MapToDto(user);
    }

    private static UserResponseDto MapToDto(User u) =>
        new(u.Id, u.Username, u.Email, u.CreatedAt);
}

namespace TaskManager.Application.DTOs;

public record RegisterUserDto(
    string Username,
    string Email,
    string Password
);

public record LoginDto(
    string Email,
    string Password
);

public record UserResponseDto(
    Guid Id,
    string Username,
    string Email,
    DateTime CreatedAt
);

public record AuthResponseDto(
    string Token,
    UserResponseDto User
);

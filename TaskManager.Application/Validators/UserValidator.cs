using System.Text.RegularExpressions;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Validators;

public static class UserValidator
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public static IEnumerable<string> Validate(RegisterUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username))
            yield return "Username is required.";
        else if (dto.Username.Length < 3 || dto.Username.Length > 50)
            yield return "Username must be between 3 and 50 characters.";

        if (string.IsNullOrWhiteSpace(dto.Email))
            yield return "Email is required.";
        else if (!EmailRegex.IsMatch(dto.Email))
            yield return "Email is not valid.";

        if (string.IsNullOrWhiteSpace(dto.Password))
            yield return "Password is required.";
        else if (dto.Password.Length < 6)
            yield return "Password must be at least 6 characters.";
    }

    public static IEnumerable<string> Validate(LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
            yield return "Email is required.";

        if (string.IsNullOrWhiteSpace(dto.Password))
            yield return "Password is required.";
    }
}

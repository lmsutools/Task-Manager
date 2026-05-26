using TaskManager.Application.DTOs;

namespace TaskManager.Application.Validators;

public static class TaskValidator
{
    public static IEnumerable<string> Validate(CreateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            yield return "Title is required.";
        else if (dto.Title.Length > 200)
            yield return "Title must be 200 characters or fewer.";

        if (string.IsNullOrWhiteSpace(dto.Description))
            yield return "Description is required.";

        if (dto.DueDate == default)
            yield return "DueDate is required.";
        else if (dto.DueDate < DateTime.UtcNow.Date)
            yield return "DueDate cannot be in the past.";

        if (!Enum.IsDefined(dto.Status))
            yield return "Status is invalid.";
    }

    public static IEnumerable<string> Validate(UpdateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            yield return "Title is required.";
        else if (dto.Title.Length > 200)
            yield return "Title must be 200 characters or fewer.";

        if (string.IsNullOrWhiteSpace(dto.Description))
            yield return "Description is required.";

        if (dto.DueDate == default)
            yield return "DueDate is required.";

        if (!Enum.IsDefined(dto.Status))
            yield return "Status is invalid.";
    }
}

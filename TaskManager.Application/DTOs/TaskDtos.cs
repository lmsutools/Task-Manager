using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

public record CreateTaskDto(
    string Title,
    string Description,
    TaskItemStatus Status,
    DateTime DueDate
);

public record UpdateTaskDto(
    string Title,
    string Description,
    TaskItemStatus Status,
    DateTime DueDate
);

public record TaskResponseDto(
    Guid Id,
    string Title,
    string Description,
    TaskItemStatus Status,
    string StatusName,
    DateTime DueDate,
    Guid UserId,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

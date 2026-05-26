using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Validators;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services;

public class TaskService(ITaskRepository taskRepository) : ITaskService
{
    public async Task<IEnumerable<TaskResponseDto>> GetTasksByUserAsync(Guid userId)
    {
        var tasks = await taskRepository.GetAllByUserIdAsync(userId);
        return tasks.Select(MapToDto);
    }

    public async Task<TaskResponseDto?> GetTaskByIdAsync(Guid id, Guid userId)
    {
        var task = await taskRepository.GetByIdAsync(id);
        if (task is null || task.UserId != userId)
            return null;
        return MapToDto(task);
    }

    public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto, Guid userId)
    {
        var errors = TaskValidator.Validate(dto).ToList();
        if (errors.Count > 0)
            throw new ValidationException(errors);

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Status = dto.Status,
            DueDate = dto.DueDate.ToUniversalTime(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await taskRepository.CreateAsync(task);
        return MapToDto(created);
    }

    public async Task<TaskResponseDto?> UpdateTaskAsync(Guid id, UpdateTaskDto dto, Guid userId)
    {
        var errors = TaskValidator.Validate(dto).ToList();
        if (errors.Count > 0)
            throw new ValidationException(errors);

        var existing = await taskRepository.GetByIdAsync(id);
        if (existing is null || existing.UserId != userId)
            return null;

        existing.Title = dto.Title.Trim();
        existing.Description = dto.Description.Trim();
        existing.Status = dto.Status;
        existing.DueDate = dto.DueDate.ToUniversalTime();
        existing.UpdatedAt = DateTime.UtcNow;

        var updated = await taskRepository.UpdateAsync(existing);
        return updated is null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteTaskAsync(Guid id, Guid userId)
    {
        var existing = await taskRepository.GetByIdAsync(id);
        if (existing is null || existing.UserId != userId)
            return false;

        return await taskRepository.DeleteAsync(id);
    }

    private static TaskResponseDto MapToDto(TaskItem t) => new(
        t.Id, t.Title, t.Description, t.Status, t.Status.ToString(),
        t.DueDate, t.UserId, t.CreatedAt, t.UpdatedAt);
}

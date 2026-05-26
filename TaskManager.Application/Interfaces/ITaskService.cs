using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskResponseDto>> GetTasksByUserAsync(Guid userId);
    Task<TaskResponseDto?> GetTaskByIdAsync(Guid id, Guid userId);
    Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto, Guid userId);
    Task<TaskResponseDto?> UpdateTaskAsync(Guid id, UpdateTaskDto dto, Guid userId);
    Task<bool> DeleteTaskAsync(Guid id, Guid userId);
}

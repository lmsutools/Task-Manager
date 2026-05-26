using FluentAssertions;
using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repoMock = new();
    private readonly TaskService _sut;
    private readonly Guid _userId = Guid.NewGuid();

    public TaskServiceTests()
    {
        _sut = new TaskService(_repoMock.Object);
    }

    [Fact]
    public async Task GetTasksByUserAsync_ReturnsAllUserTasks()
    {
        var tasks = new List<TaskItem>
        {
            new() { Id = Guid.NewGuid(), Title = "Task 1", Description = "Desc 1", Status = TaskItemStatus.Todo, DueDate = DateTime.UtcNow.AddDays(1), UserId = _userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Title = "Task 2", Description = "Desc 2", Status = TaskItemStatus.Done, DueDate = DateTime.UtcNow.AddDays(2), UserId = _userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllByUserIdAsync(_userId)).ReturnsAsync(tasks);

        var result = await _sut.GetTasksByUserAsync(_userId);

        result.Should().HaveCount(2);
        result.First().Title.Should().Be("Task 1");
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsTask_WhenBelongsToUser()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, Title = "T", Description = "D", Status = TaskItemStatus.Todo, DueDate = DateTime.UtcNow.AddDays(1), UserId = _userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);

        var result = await _sut.GetTaskByIdAsync(taskId, _userId);

        result.Should().NotBeNull();
        result!.Id.Should().Be(taskId);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenBelongsToDifferentUser()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, Title = "T", Description = "D", Status = TaskItemStatus.Todo, DueDate = DateTime.UtcNow.AddDays(1), UserId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);

        var result = await _sut.GetTaskByIdAsync(taskId, _userId);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateTaskAsync_CreatesTask_WhenValid()
    {
        var dto = new CreateTaskDto("My Task", "My Description", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(5));
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        var result = await _sut.CreateTaskAsync(dto, _userId);

        result.Should().NotBeNull();
        result.Title.Should().Be("My Task");
        result.UserId.Should().Be(_userId);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task CreateTaskAsync_ThrowsValidationException_WhenTitleEmpty()
    {
        var dto = new CreateTaskDto("", "Desc", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(1));

        var act = async () => await _sut.CreateTaskAsync(dto, _userId);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(ex => ex.Errors.Any(e => e.Contains("Title")));
    }

    [Fact]
    public async Task CreateTaskAsync_ThrowsValidationException_WhenDueDateInPast()
    {
        var dto = new CreateTaskDto("Valid Title", "Desc", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(-3));

        var act = async () => await _sut.CreateTaskAsync(dto, _userId);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(ex => ex.Errors.Any(e => e.Contains("past")));
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesTask_WhenOwnedByUser()
    {
        var taskId = Guid.NewGuid();
        var existing = new TaskItem { Id = taskId, Title = "Old", Description = "Old Desc", Status = TaskItemStatus.Todo, DueDate = DateTime.UtcNow.AddDays(1), UserId = _userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        var dto = new UpdateTaskDto("New Title", "New Desc", TaskItemStatus.InProgress, DateTime.UtcNow.AddDays(10));

        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync((TaskItem t) => t);

        var result = await _sut.UpdateTaskAsync(taskId, dto, _userId);

        result.Should().NotBeNull();
        result!.Title.Should().Be("New Title");
        result.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public async Task UpdateTaskAsync_ReturnsNull_WhenTaskNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TaskItem?)null);
        var dto = new UpdateTaskDto("Title", "Desc", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(1));

        var result = await _sut.UpdateTaskAsync(Guid.NewGuid(), dto, _userId);

        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteTaskAsync_ReturnsTrue_WhenTaskExistsAndOwned()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, UserId = _userId, Title = "T", Description = "D", DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _repoMock.Setup(r => r.DeleteAsync(taskId)).ReturnsAsync(true);

        var result = await _sut.DeleteTaskAsync(taskId, _userId);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteTaskAsync_ReturnsFalse_WhenTaskBelongsToDifferentUser()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, UserId = Guid.NewGuid(), Title = "T", Description = "D", DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);

        var result = await _sut.DeleteTaskAsync(taskId, _userId);

        result.Should().BeFalse();
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }
}

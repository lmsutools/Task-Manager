using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManager.API.Controllers;
using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests.Controllers;

public class TasksControllerTests
{
    private readonly Mock<ITaskService> _serviceMock = new();
    private readonly TasksController _sut;
    private readonly Guid _userId = Guid.NewGuid();

    public TasksControllerTests()
    {
        _sut = new TasksController(_serviceMock.Object);
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, _userId.ToString()) };
        var identity = new ClaimsIdentity(claims, "Test");
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    [Fact]
    public async Task GetAll_ReturnsOk_WithTasks()
    {
        var tasks = new List<TaskResponseDto>
        {
            new(Guid.NewGuid(), "Task 1", "Desc", TaskItemStatus.Todo, "Todo", DateTime.UtcNow.AddDays(1), _userId, DateTime.UtcNow, DateTime.UtcNow)
        };
        _serviceMock.Setup(s => s.GetTasksByUserAsync(_userId)).ReturnsAsync(tasks);

        var result = await _sut.GetAll();

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(tasks);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskResponseDto(taskId, "Task", "Desc", TaskItemStatus.InProgress, "InProgress", DateTime.UtcNow.AddDays(1), _userId, DateTime.UtcNow, DateTime.UtcNow);
        _serviceMock.Setup(s => s.GetTaskByIdAsync(taskId, _userId)).ReturnsAsync(task);

        var result = await _sut.GetById(taskId);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        _serviceMock.Setup(s => s.GetTaskByIdAsync(It.IsAny<Guid>(), _userId)).ReturnsAsync((TaskResponseDto?)null);

        var result = await _sut.GetById(Guid.NewGuid());

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Create_ReturnsCreated_WhenValid()
    {
        var dto = new CreateTaskDto("New Task", "Description", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(5));
        var created = new TaskResponseDto(Guid.NewGuid(), "New Task", "Description", TaskItemStatus.Todo, "Todo", DateTime.UtcNow.AddDays(5), _userId, DateTime.UtcNow, DateTime.UtcNow);
        _serviceMock.Setup(s => s.CreateTaskAsync(dto, _userId)).ReturnsAsync(created);

        var result = await _sut.Create(dto);

        result.Should().BeOfType<CreatedAtActionResult>();
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenValidationFails()
    {
        var dto = new CreateTaskDto("", "Description", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(1));
        _serviceMock.Setup(s => s.CreateTaskAsync(dto, _userId))
            .ThrowsAsync(new ValidationException(["Title is required."]));

        var result = await _sut.Create(dto);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenDeleted()
    {
        var taskId = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeleteTaskAsync(taskId, _userId)).ReturnsAsync(true);

        var result = await _sut.Delete(taskId);

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenMissing()
    {
        _serviceMock.Setup(s => s.DeleteTaskAsync(It.IsAny<Guid>(), _userId)).ReturnsAsync(false);

        var result = await _sut.Delete(Guid.NewGuid());

        result.Should().BeOfType<NotFoundResult>();
    }
}

using FluentAssertions;
using TaskManager.Application.DTOs;
using TaskManager.Application.Validators;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests.Validators;

public class TaskValidatorTests
{
    [Fact]
    public void Validate_Create_ReturnsNoErrors_WhenValid()
    {
        var dto = new CreateTaskDto("Valid Title", "Valid Description", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(3));
        var errors = TaskValidator.Validate(dto).ToList();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_Create_ReturnsError_WhenTitleEmpty()
    {
        var dto = new CreateTaskDto("", "Description", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(1));
        var errors = TaskValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("Title"));
    }

    [Fact]
    public void Validate_Create_ReturnsError_WhenTitleTooLong()
    {
        var dto = new CreateTaskDto(new string('x', 201), "Description", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(1));
        var errors = TaskValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("200"));
    }

    [Fact]
    public void Validate_Create_ReturnsError_WhenDescriptionEmpty()
    {
        var dto = new CreateTaskDto("Title", "", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(1));
        var errors = TaskValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("Description"));
    }

    [Fact]
    public void Validate_Create_ReturnsError_WhenDueDateInPast()
    {
        var dto = new CreateTaskDto("Title", "Desc", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(-1));
        var errors = TaskValidator.Validate(dto).ToList();
        errors.Should().ContainSingle(e => e.Contains("past"));
    }

    [Fact]
    public void Validate_Create_CanReturnMultipleErrors()
    {
        var dto = new CreateTaskDto("", "", TaskItemStatus.Todo, DateTime.UtcNow.AddDays(-5));
        var errors = TaskValidator.Validate(dto).ToList();
        errors.Should().HaveCountGreaterThanOrEqualTo(2);
    }
}

using System.ComponentModel.DataAnnotations;
using Tracker.Domain;

namespace Tracker.Application.Contracts;

public sealed record TaskDto(Guid Id, Guid ProjectId, string Title, WorkStatus Status, Guid? AssigneeId, DateOnly? Deadline);

public sealed class CreateTaskRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public required string Title { get; init; }
    public Guid? AssigneeId { get; init; }
    public DateOnly? Deadline { get; init; }
}

public sealed class ChangeStatusRequest
{
    public required WorkStatus Status { get; init; }
}

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> ListAsync(Guid projectId, CancellationToken ct);
    Task<TaskDto> CreateAsync(Guid projectId, CreateTaskRequest request, CancellationToken ct);
    Task ChangeStatusAsync(Guid taskId, ChangeStatusRequest request, CancellationToken ct);
}

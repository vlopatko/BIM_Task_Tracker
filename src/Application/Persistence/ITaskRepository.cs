using Tracker.Domain;

namespace Tracker.Application.Persistence;

public interface ITaskRepository
{
    Task<IReadOnlyList<WorkItem>> ListAsync(Guid projectId, CancellationToken ct);
    Task AddAsync(WorkItem entity, CancellationToken ct);
    Task<bool> UpdateStatusAsync(Guid taskId, WorkStatus status, CancellationToken ct);
}

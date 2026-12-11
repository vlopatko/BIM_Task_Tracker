using Microsoft.EntityFrameworkCore;
using Tracker.Application.Persistence;
using Tracker.Domain;

namespace Tracker.Infrastructure.Persistence;

internal sealed class TaskRepository(TrackerDbContext db) : ITaskRepository
{
    public async Task<IReadOnlyList<WorkItem>> ListAsync(Guid projectId, CancellationToken ct) =>
        await db.Set<WorkItem>().AsNoTracking()
            .Where(row => row.ProjectId == projectId)
            .OrderBy(t => t.Id)
            .ToListAsync(ct);

    public async Task AddAsync(WorkItem entity, CancellationToken ct)
    {
        db.Set<WorkItem>().Add(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> UpdateStatusAsync(Guid taskId, WorkStatus status, CancellationToken ct) =>
        await db.Set<WorkItem>().Where(t => t.Id == taskId)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.Status, status), ct) == 1;
}

using Microsoft.EntityFrameworkCore;
using Tracker.Application.Persistence;
using Tracker.Domain;

namespace Tracker.Infrastructure.Persistence;

internal sealed class ProjectRepository(TrackerDbContext db) : IProjectRepository
{
    public async Task<IReadOnlyList<Project>> ListAsync(CancellationToken ct) =>
        await db.Set<Project>().AsNoTracking()
            .OrderBy(p => p.Name).ThenBy(p => p.Id)
            .ToListAsync(ct);
}

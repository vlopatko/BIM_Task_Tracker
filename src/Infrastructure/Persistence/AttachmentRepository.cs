using Microsoft.EntityFrameworkCore;
using Tracker.Application.Persistence;
using Tracker.Domain;

namespace Tracker.Infrastructure.Persistence;

internal sealed class AttachmentRepository(TrackerDbContext db) : IAttachmentRepository
{
    public async Task<IReadOnlyList<Attachment>> ListAsync(Guid taskId, CancellationToken ct) =>
        await db.Set<Attachment>().AsNoTracking()
            .Where(row => row.TaskId == taskId)
            .OrderBy(a => a.FileName).ThenBy(a => a.Id)
            .ToListAsync(ct);

    public async Task AddAsync(Attachment entity, CancellationToken ct)
    {
        db.Set<Attachment>().Add(entity);
        await db.SaveChangesAsync(ct);
    }
}

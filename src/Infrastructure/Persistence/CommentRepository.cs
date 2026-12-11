using Microsoft.EntityFrameworkCore;
using Tracker.Application.Persistence;
using Tracker.Domain;

namespace Tracker.Infrastructure.Persistence;

internal sealed class CommentRepository(TrackerDbContext db) : ICommentRepository
{
    public async Task<IReadOnlyList<Comment>> ListAsync(Guid taskId, CancellationToken ct) =>
        await db.Set<Comment>().AsNoTracking()
            .Where(row => row.TaskId == taskId)
            .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
            .ToListAsync(ct);

    public async Task AddAsync(Comment entity, CancellationToken ct)
    {
        db.Set<Comment>().Add(entity);
        await db.SaveChangesAsync(ct);
    }
}

using Tracker.Domain;

namespace Tracker.Application.Persistence;

public interface ICommentRepository
{
    Task<IReadOnlyList<Comment>> ListAsync(Guid taskId, CancellationToken ct);
    Task AddAsync(Comment entity, CancellationToken ct);
}

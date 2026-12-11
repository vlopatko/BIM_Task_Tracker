using Tracker.Domain;

namespace Tracker.Application.Persistence;

public interface IAttachmentRepository
{
    Task<IReadOnlyList<Attachment>> ListAsync(Guid taskId, CancellationToken ct);
    Task AddAsync(Attachment entity, CancellationToken ct);
}

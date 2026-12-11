using Tracker.Domain;

namespace Tracker.Application.Persistence;

public interface IProjectRepository
{
    Task<IReadOnlyList<Project>> ListAsync(CancellationToken ct);
}

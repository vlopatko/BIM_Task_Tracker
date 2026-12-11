namespace Tracker.Application.Contracts;

public sealed record ProjectDto(Guid Id, string Name);

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> ListAsync(CancellationToken ct);
}

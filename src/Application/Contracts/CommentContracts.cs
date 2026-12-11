using System.ComponentModel.DataAnnotations;

namespace Tracker.Application.Contracts;

public sealed record CommentDto(Guid Id, Guid TaskId, Guid AuthorId, string Body, DateTimeOffset CreatedAt);

public sealed class AddCommentRequest
{
    [Required, StringLength(4000, MinimumLength = 1)]
    public required string Body { get; init; }
}

public interface ICommentService
{
    Task<IReadOnlyList<CommentDto>> ListAsync(Guid taskId, CancellationToken ct);
    Task<CommentDto> AddAsync(Guid taskId, Guid authorId, AddCommentRequest request, CancellationToken ct);
}

using System.ComponentModel.DataAnnotations;

namespace Tracker.Application.Contracts;

public sealed record AttachmentDto(Guid Id, Guid TaskId, string FileName, string ContentType, long SizeBytes);

public sealed class AddAttachmentRequest
{
    [Required, StringLength(255, MinimumLength = 1)]
    public required string FileName { get; init; }
    [Required, StringLength(127, MinimumLength = 1)]
    public required string ContentType { get; init; }
    [Range(typeof(long), "0", "9223372036854775807")]
    public required long SizeBytes { get; init; }
}

public interface IAttachmentService
{
    Task<IReadOnlyList<AttachmentDto>> ListAsync(Guid taskId, CancellationToken ct);
    Task<AttachmentDto> AddAsync(Guid taskId, AddAttachmentRequest request, CancellationToken ct);
}

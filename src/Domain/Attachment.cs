namespace Tracker.Domain;

public sealed class Attachment
{
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public required string FileName { get; set; }
    public required string ContentType { get; set; }
    public long SizeBytes { get; set; }
}

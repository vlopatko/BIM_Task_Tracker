namespace Tracker.Domain;

public sealed class TrackerUser
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
}

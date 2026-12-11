namespace Tracker.Domain;

public sealed class Project
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
}

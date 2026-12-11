namespace Tracker.Domain;

public sealed class WorkItem
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public required string Title { get; set; }
    public WorkStatus Status { get; set; }
    public Guid? AssigneeId { get; set; }
    public DateOnly? Deadline { get; set; }
}

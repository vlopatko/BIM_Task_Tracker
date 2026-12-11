using Microsoft.EntityFrameworkCore;
using Tracker.Domain;

namespace Tracker.Infrastructure;

internal static class DemoData
{
    public static void Configure(ModelBuilder model)
    {
        var projectId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        var userId = Guid.Parse("20000000-0000-0000-0000-000000000001");
        var taskId = Guid.Parse("30000000-0000-0000-0000-000000000001");

        model.Entity<Project>().HasData(new Project { Id = projectId, Name = "Bridge inspection" });
        model.Entity<TrackerUser>().HasData(new TrackerUser { Id = userId, Name = "Alex" });
        model.Entity<ProjectMember>().HasData(new ProjectMember { ProjectId = projectId, UserId = userId });
        model.Entity<WorkItem>().HasData(new WorkItem
        {
            Id = taskId, ProjectId = projectId, AssigneeId = userId, Title = "Review deck drawing",
            Status = WorkStatus.InProgress, Deadline = new DateOnly(2027, 1, 15)
        });
        model.Entity<Attachment>().HasData(new Attachment
        {
            Id = Guid.Parse("40000000-0000-0000-0000-000000000001"), TaskId = taskId,
            FileName = "deck.pdf", ContentType = "application/pdf", SizeBytes = 2048
        });
        model.Entity<Comment>().HasData(new Comment
        {
            Id = Guid.Parse("50000000-0000-0000-0000-000000000001"), TaskId = taskId, AuthorId = userId,
            Body = "Check the expansion joint detail.", CreatedAt = DateTimeOffset.UnixEpoch.AddDays(20300)
        });
    }
}

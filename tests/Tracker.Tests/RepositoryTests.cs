using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tracker.Application.Persistence;
using Tracker.Domain;
using Tracker.Infrastructure;

namespace Tracker.Tests;

[Trait("Category", "Postgres")]
public sealed class RepositoryTests(PostgresFixture fixture) : IClassFixture<PostgresFixture>
{
    private static readonly Guid ProjectId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid UserId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid TaskId = Guid.Parse("30000000-0000-0000-0000-000000000001");

    [Fact]
    public async Task ReapplyingMigrationsPreservesLinkedSeedData()
    {
        await using var scope = fixture.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<TrackerDbContext>();
        await db.Database.MigrateAsync();
        Assert.False(db.Database.HasPendingModelChanges());

        var projects = await services.GetRequiredService<IProjectRepository>().ListAsync(default);
        var tasks = await services.GetRequiredService<ITaskRepository>().ListAsync(ProjectId, default);
        var comments = await services.GetRequiredService<ICommentRepository>().ListAsync(TaskId, default);
        var files = await services.GetRequiredService<IAttachmentRepository>().ListAsync(TaskId, default);

        Assert.Equal(ProjectId, Assert.Single(projects).Id);
        var task = Assert.Single(tasks);
        Assert.Equal(TaskId, task.Id);
        Assert.Equal(UserId, task.AssigneeId);
        Assert.Equal(UserId, Assert.Single(comments).AuthorId);
        Assert.Equal("deck.pdf", Assert.Single(files).FileName);
    }

    [Fact]
    public async Task TaskCanBeCreatedUnassignedAndUpdatedWithinItsProject()
    {
        await using var scope = fixture.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackerDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var tasks = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
        var task = new WorkItem { ProjectId = ProjectId, Title = "Review", Status = WorkStatus.Open };
        await tasks.AddAsync(task, default);
        Assert.True(await tasks.UpdateStatusAsync(task.Id, WorkStatus.Done, default));
        Assert.False(await tasks.UpdateStatusAsync(Guid.NewGuid(), WorkStatus.Done, default));

        var saved = Assert.Single(await tasks.ListAsync(ProjectId, default), item => item.Id == task.Id);
        Assert.Null(saved.AssigneeId);
        Assert.Equal(WorkStatus.Done, saved.Status);
        Assert.Empty(await tasks.ListAsync(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task CommentsAreChronologicalAndAttachmentsBelongToTheirTask()
    {
        await using var scope = fixture.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<TrackerDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var comments = services.GetRequiredService<ICommentRepository>();
        var files = services.GetRequiredService<IAttachmentRepository>();
        var comment = new Comment
        {
            TaskId = TaskId, AuthorId = UserId, Body = "Earlier note", CreatedAt = DateTimeOffset.UnixEpoch
        };
        var file = new Attachment
        {
            TaskId = TaskId, FileName = "notes.txt", ContentType = "text/plain", SizeBytes = 20
        };
        await comments.AddAsync(comment, default);
        await files.AddAsync(file, default);

        var saved = await comments.ListAsync(TaskId, default);
        Assert.Equal(2, saved.Count);
        Assert.Equal(comment.Id, saved[0].Id);
        Assert.Contains(await files.ListAsync(TaskId, default), item => item.Id == file.Id && item.SizeBytes == 20);
        Assert.Empty(await comments.ListAsync(Guid.NewGuid(), default));
        Assert.Empty(await files.ListAsync(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task ExistingUserOutsideProjectCannotBeAssigned()
    {
        await using var scope = fixture.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackerDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var outsider = new TrackerUser { Name = "Outsider" };
        db.Add(outsider);
        await db.SaveChangesAsync();
        var tasks = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
        var task = new WorkItem { ProjectId = ProjectId, AssigneeId = outsider.Id, Title = "Review" };

        var error = await Assert.ThrowsAsync<DbUpdateException>(() => tasks.AddAsync(task, default));
        var postgres = Assert.IsType<PostgresException>(error.InnerException);
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, postgres.SqlState);
    }

    [Fact]
    public async Task DatabaseRejectsUndefinedStatus()
    {
        await using var scope = fixture.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<TrackerDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var tasks = services.GetRequiredService<ITaskRepository>();

        var error = await Assert.ThrowsAsync<PostgresException>(() =>
            tasks.UpdateStatusAsync(TaskId, (WorkStatus)99, default));
        Assert.Equal("ck_tasks_status", error.ConstraintName);
    }

    [Fact]
    public async Task DatabaseRejectsNegativeFileSize()
    {
        await using var scope = fixture.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackerDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var files = scope.ServiceProvider.GetRequiredService<IAttachmentRepository>();
        var file = new Attachment
        {
            TaskId = TaskId, FileName = "bad.txt", ContentType = "text/plain", SizeBytes = -1
        };

        var error = await Assert.ThrowsAsync<DbUpdateException>(() => files.AddAsync(file, default));
        var postgres = Assert.IsType<PostgresException>(error.InnerException);
        Assert.Equal("ck_attachment_size", postgres.ConstraintName);
    }
}

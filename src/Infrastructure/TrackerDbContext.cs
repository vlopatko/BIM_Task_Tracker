using Microsoft.EntityFrameworkCore;
using Tracker.Domain;

namespace Tracker.Infrastructure;

public sealed class TrackerDbContext(DbContextOptions<TrackerDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder model)
    {
        var projects = model.Entity<Project>();
        projects.ToTable("projects");
        projects.Property(p => p.Name).HasMaxLength(160);

        var users = model.Entity<TrackerUser>();
        users.ToTable("users");
        users.Property(u => u.Name).HasMaxLength(120);

        var members = model.Entity<ProjectMember>();
        members.ToTable("project_members");
        members.HasKey(m => new { m.ProjectId, m.UserId });
        members.HasOne<Project>().WithMany().HasForeignKey(m => m.ProjectId);
        members.HasOne<TrackerUser>().WithMany().HasForeignKey(m => m.UserId);

        var tasks = model.Entity<WorkItem>();
        tasks.ToTable("tasks", t => t.HasCheckConstraint("ck_tasks_status",
            "\"Status\" IN ('Open', 'InProgress', 'Done')"));
        tasks.Property(t => t.Title).HasMaxLength(200);
        tasks.Property(t => t.Status).HasConversion<string>().HasMaxLength(16);
        tasks.HasOne<Project>().WithMany().HasForeignKey(t => t.ProjectId);
        tasks.HasOne<ProjectMember>().WithMany()
            .HasForeignKey(t => new { t.ProjectId, t.AssigneeId })
            .OnDelete(DeleteBehavior.Restrict);

        var attachments = model.Entity<Attachment>();
        attachments.ToTable("attachments", t => t.HasCheckConstraint("ck_attachment_size", "\"SizeBytes\" >= 0"));
        attachments.Property(a => a.FileName).HasMaxLength(255);
        attachments.Property(a => a.ContentType).HasMaxLength(127);
        attachments.HasOne<WorkItem>().WithMany().HasForeignKey(a => a.TaskId);

        var comments = model.Entity<Comment>();
        comments.ToTable("comments");
        comments.Property(c => c.Body).HasMaxLength(4000);
        comments.HasOne<WorkItem>().WithMany().HasForeignKey(c => c.TaskId);
        comments.HasOne<TrackerUser>().WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
        comments.HasIndex(c => new { c.TaskId, c.CreatedAt });

        DemoData.Configure(model);
    }
}

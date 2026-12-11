using Microsoft.AspNetCore.Mvc;
using Tracker.Application.Contracts;

namespace Tracker.Api.Controllers;

public sealed class CommentsController : ContractController
{
    /// <summary>List comments on a task.</summary>
    /// <remarks>Comments are ordered oldest first. createdAt is an ISO 8601 timestamp.</remarks>
    [HttpGet("api/tasks/{taskId:guid}/comments")]
    [ProducesResponseType(typeof(IReadOnlyList<CommentDto>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public IActionResult List(Guid taskId) => Pending();

    /// <summary>Add a comment to a task.</summary>
    /// <remarks>The intended API derives authorId from the authenticated user and sets createdAt on the server.</remarks>
    [HttpPost("api/tasks/{taskId:guid}/comments")]
    [ProducesResponseType(typeof(CommentDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public IActionResult Add(Guid taskId, [FromBody] AddCommentRequest request) => Pending();
}

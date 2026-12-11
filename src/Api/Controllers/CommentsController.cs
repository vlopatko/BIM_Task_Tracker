using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Tracker.Application.Contracts;

namespace Tracker.Api.Controllers;

public sealed class CommentsController : ContractController
{
    /// <summary>List comments on a task.</summary>
    /// <remarks>Comments are ordered oldest first. createdAt is an ISO 8601 timestamp.</remarks>
    [HttpGet("api/tasks/{taskId:guid}/comments")]
    [ProducesResponseType(typeof(IReadOnlyList<CommentDto>), 200, "application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 404, "application/problem+json")]
    public IActionResult List(Guid taskId) => Pending();

    /// <summary>Add a comment to a task.</summary>
    /// <remarks>The intended API derives authorId from the authenticated user and sets createdAt on the server.</remarks>
    [HttpPost("api/tasks/{taskId:guid}/comments")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 415, "application/problem+json")]
    [ProducesResponseType(typeof(CommentDto), 201, "application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 404, "application/problem+json")]
    public IActionResult Add(Guid taskId, [FromBody, Required] AddCommentRequest request) => Pending();
}

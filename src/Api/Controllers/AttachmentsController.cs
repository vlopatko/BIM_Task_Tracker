using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Tracker.Application.Contracts;

namespace Tracker.Api.Controllers;

public sealed class AttachmentsController : ContractController
{
    /// <summary>List attachment metadata for a task.</summary>
    /// <remarks>Returns the file name, media type and size in bytes.</remarks>
    [HttpGet("api/tasks/{taskId:guid}/attachments")]
    [ProducesResponseType(typeof(IReadOnlyList<AttachmentDto>), 200, "application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 404, "application/problem+json")]
    public IActionResult List(Guid taskId) => Pending();

    /// <summary>Attach file metadata to a task.</summary>
    /// <remarks>Send a JSON object containing the file name, media type and size in bytes.</remarks>
    [HttpPost("api/tasks/{taskId:guid}/attachments")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 415, "application/problem+json")]
    [ProducesResponseType(typeof(AttachmentDto), 201, "application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 404, "application/problem+json")]
    public IActionResult Add(Guid taskId, [FromBody, Required] AddAttachmentRequest request) => Pending();
}

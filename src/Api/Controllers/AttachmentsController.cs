using Microsoft.AspNetCore.Mvc;
using Tracker.Application.Contracts;

namespace Tracker.Api.Controllers;

public sealed class AttachmentsController : ContractController
{
    /// <summary>List attachment metadata for a task.</summary>
    /// <remarks>Returns the file name, media type and size in bytes.</remarks>
    [HttpGet("api/tasks/{taskId:guid}/attachments")]
    [ProducesResponseType(typeof(IReadOnlyList<AttachmentDto>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public IActionResult List(Guid taskId) => Pending();

    /// <summary>Attach file metadata to a task.</summary>
    /// <remarks>Send a JSON object containing the file name, media type and size in bytes.</remarks>
    [HttpPost("api/tasks/{taskId:guid}/attachments")]
    [ProducesResponseType(typeof(AttachmentDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public IActionResult Add(Guid taskId, [FromBody] AddAttachmentRequest request) => Pending();
}

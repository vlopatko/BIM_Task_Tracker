using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Tracker.Application.Contracts;

namespace Tracker.Api.Controllers;

public sealed class TasksController : ContractController
{
    /// <summary>List tasks in a project.</summary>
    /// <remarks>A project with no tasks returns an empty array.</remarks>
    [HttpGet("api/projects/{projectId:guid}/tasks")]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), 200, "application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 404, "application/problem+json")]
    public IActionResult List(Guid projectId) => Pending();

    /// <summary>Create a project task.</summary>
    /// <remarks>Initial status is Open. Omit assigneeId for an unassigned task. A supplied assignee must belong to the project. Deadline is an optional calendar date (YYYY-MM-DD).</remarks>
    [HttpPost("api/projects/{projectId:guid}/tasks")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 415, "application/problem+json")]
    [ProducesResponseType(typeof(TaskDto), 201, "application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 404, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), 409, "application/problem+json")]
    public IActionResult Create(Guid projectId, [FromBody, Required] CreateTaskRequest request) => Pending();

    /// <summary>Change the status of a task.</summary>
    /// <remarks>Use Open, InProgress or Done. The successful response has no body.</remarks>
    [HttpPatch("api/tasks/{taskId:guid}/status")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), 415, "application/problem+json")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404, "application/problem+json")]
    public IActionResult ChangeStatus(Guid taskId, [FromBody, Required] ChangeStatusRequest request) => Pending();
}

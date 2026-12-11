using Microsoft.AspNetCore.Mvc;
using Tracker.Application.Contracts;

namespace Tracker.Api.Controllers;

public sealed class ProjectsController : ContractController
{
    /// <summary>List projects.</summary>
    /// <remarks>An empty collection is valid.</remarks>
    [HttpGet("api/projects")]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectDto>), 200, "application/json")]
    public IActionResult List() => Pending();
}

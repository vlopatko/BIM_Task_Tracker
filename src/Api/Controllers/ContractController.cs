using Microsoft.AspNetCore.Mvc;

namespace Tracker.Api.Controllers;

[ApiController]
[ProducesResponseType(typeof(ValidationProblemDetails), 400, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), 401, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), 501, "application/problem+json")]
public abstract class ContractController : ControllerBase
{
    protected ObjectResult Pending() => Problem(
        statusCode: StatusCodes.Status501NotImplemented,
        title: "Operation is specified but not implemented.");
}

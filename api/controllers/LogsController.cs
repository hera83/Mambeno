using api.Dtos.Logs;
using api.Infrastructure.Authentication;
using api.Repositories.Logs.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
[Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
public class LogsController(ILogRepository logRepository) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Search the application log, newest first.")]
    [EndpointDescription("All filters are optional and combined (AND). Times are UTC.")]
    [ProducesResponseType<SearchLogsResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<SearchLogsResponseDto>> Search([FromQuery] SearchLogsRequestDto request, CancellationToken cancellationToken)
    {
        var result = await logRepository.SearchAsync(request.ToSearchLogsDto(), cancellationToken);
        return Ok(result.ToSearchLogsResponseDto());
    }
}

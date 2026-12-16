using System.ComponentModel;
using api.Dtos.Logs;
using api.Infrastructure.Authentication;
using api.Infrastructure.Mcp;
using api.Repositories.Logs.Interfaces;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class LogsTools(ILogRepository logRepository)
{
    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerTool(Name = "logs_search", Title = "Search the log",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Searches the server's log with filters on level, text and time interval (UTC) and returns one page, newest first.
        Use it for troubleshooting, for example to find errors around a certain time or the result of the nightly recipe sync. Get more with page.
        Access: Master key only.
        Errors: 400 on invalid input (page below 1 or pageSize outside 1-500).
        API: GET /api/Logs/Search
        """)]
    public async Task<SearchLogsResponseDto> Search(
        [Description("Filters and paging. All filters are optional.")] SearchLogsRequestDto request,
        CancellationToken cancellationToken)
    {
        McpValidation.Validate(request);
        var result = await logRepository.SearchAsync(request.ToSearchLogsDto(), cancellationToken);
        return result.ToSearchLogsResponseDto();
    }
}

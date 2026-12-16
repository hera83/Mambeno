using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace api.Dtos.Logs;

[Description("Filters and paging for the log search. All filters are optional and combined (AND).")]
public class SearchLogsRequestDto
{
    [Description("Exact Serilog level, e.g. Information, Warning or Error.")]
    [FromQuery(Name = "level")]
    public string? Level { get; set; }

    [Description("Text in the log message (case-insensitive for a-z). % and _ are ordinary characters.")]
    [FromQuery(Name = "text")]
    public string? Text { get; set; }

    [Description("Only entries at or after this time (UTC if no time zone is given).")]
    [FromQuery(Name = "fromUtc")]
    public DateTime? FromUtc { get; set; }

    [Description("Only entries before this time (UTC if no time zone is given).")]
    [FromQuery(Name = "toUtc")]
    public DateTime? ToUtc { get; set; }

    [Description("Page number, starting at 1.")]
    [Range(1, int.MaxValue)]
    [FromQuery(Name = "page")]
    public int Page { get; set; } = 1;

    [Description("Entries per page (1–500). Default 50.")]
    [Range(1, 500)]
    [FromQuery(Name = "pageSize")]
    public int PageSize { get; set; } = 50;
}

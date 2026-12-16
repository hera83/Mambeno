using System.ComponentModel;

namespace api.Dtos.Logs;

[Description("One page of log entries, newest first.")]
public class SearchLogsResponseDto
{
    [Description("The log entries on this page, newest first.")]
    public List<LogItemDto> Items { get; set; } = [];

    [Description("Number of entries that match the filters.")]
    public int TotalCount { get; set; }

    [Description("The page number.")]
    public int Page { get; set; }

    [Description("Entries per page.")]
    public int PageSize { get; set; }
}

using api.Repositories.Logs.Dtos;

namespace api.Dtos.Logs;

public static class LogsMapper
{
    public static SearchLogsDto ToSearchLogsDto(this LogSearchRequestDto request) => new()
    {
        Level = request.Level,
        Text = request.Search,
        FromUtc = AsUtc(request.From),
        ToUtc = AsUtc(request.To),
        Page = request.Page,
        PageSize = request.PageSize
    };

    public static LogSearchResponseDto ToLogSearchResponseDto(this LogSearchResultDto result) => new()
    {
        Items = result.Items.Select(x => new LogEntryDto
        {
            Id = x.Id,
            Timestamp = x.TimestampUtc,
            Level = x.Level,
            Message = x.Message,
            Exception = x.Exception,
            Properties = x.Properties
        }).ToList(),
        TotalCount = result.TotalCount,
        Page = result.Page,
        PageSize = result.PageSize
    };

    // Tidspunkter uden tidszone er UTC (ellers ville ToUniversalTime i repositoriet læse dem som lokal tid).
    private static DateTime? AsUtc(DateTime? value) => value switch
    {
        null => null,
        { Kind: DateTimeKind.Local } local => local.ToUniversalTime(),
        { } other => DateTime.SpecifyKind(other, DateTimeKind.Utc)
    };
}

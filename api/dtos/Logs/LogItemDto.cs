using System.ComponentModel;

namespace api.Dtos.Logs;

[Description("One log entry.")]
public class LogItemDto
{
    [Description("The entry's id. Higher ids are newer.")]
    public long Id { get; set; }

    [Description("When the entry was written (UTC).")]
    public DateTime TimestampUtc { get; set; }

    [Description("Serilog level, e.g. Information, Warning or Error.")]
    public string Level { get; set; } = string.Empty;

    [Description("The rendered log message.")]
    public string Message { get; set; } = string.Empty;

    [Description("The exception with stack trace, or null.")]
    public string? Exception { get; set; }

    [Description("The entry's structured properties as JSON, or null.")]
    public string? Properties { get; set; }
}

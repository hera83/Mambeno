using System.ComponentModel;
using api.Infrastructure.Mcp;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class GuideTools
{
    [McpServerTool(Name = "get_guide", Title = "Read the guide",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("""
        Returns the usage guide for this server as markdown: concepts, fields, rules and workflows step by step.
        Call it without topic to get the overview and the list of topics. Read the topic for an area before using its tools the first time.
        Access: All keys (the master key and issued keys).
        Errors: 404 if the topic doesn't exist.
        """)]
    public static string GetGuide(
        [Description("The topic, for example a tool prefix such as recipes. Leave it out to get the overview with all topics.")] string? topic = null)
    {
        if (string.IsNullOrWhiteSpace(topic))
        {
            return McpGuide.Read(McpGuide.OverviewTopic) + "\n\n## Topics\n\n" +
                string.Join("\n", McpGuide.Topics.Select(x => $"- `{x}`: {McpGuide.Title(x)}"));
        }

        return McpGuide.Read(topic)
            ?? throw McpErrors.NotFound($"The topic '{topic}' doesn't exist. Topics: {string.Join(", ", McpGuide.Topics)}.");
    }
}

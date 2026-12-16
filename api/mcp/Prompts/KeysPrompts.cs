using System.ComponentModel;
using api.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;

namespace api.Mcp.Prompts;

[McpServerPromptType]
public class KeysPrompts
{
    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerPrompt(Name = "keys_issue", Title = "Issue an API key")]
    [Description("""
        Step by step: issue a new API key to a client and hand the raw key over safely.
        Access: Master key only.
        """)]
    public static string Issue(
        [Description("Name of the client or person the key is for, e.g. \"Kitchen tablet\".")] string name) => $"""
        Issue a new API key named "{name}". Follow the steps:

        1. Call `keys_get_all`, and check whether a key with the same or a similar name already exists. If so, ask the user whether to create a new one anyway, or roll over the existing one with `keys_rollover`.
        2. Ask the user for an optional contact person, note and expiry time (UTC).
        3. Call `keys_create` with `name` "{name}" and the optional fields.
        4. Give the user the raw `key` from the response, and tell them it is shown only this once and must be stored safely. Don't repeat it later.
        """;
}

using System.ComponentModel;
using api.Dtos.Keys;
using api.Infrastructure.Authentication;
using api.Infrastructure.Mcp;
using api.Repositories.ApiKeys.Interfaces;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class KeysTools(IApiKeyRepository apiKeyRepository)
{
    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerTool(Name = "keys_get_all", Title = "Get all API keys",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Returns all issued API keys, sorted by name. The key values are never shown, only a short preview.
        Use it to find a key's id before keys_get_by_id, keys_update, keys_delete or keys_rollover.
        Access: Master key only.
        Errors: none expected.
        API: GET /api/Keys/GetAll
        """)]
    public async Task<List<GetAllKeysResponseDto>> GetAll(CancellationToken cancellationToken)
    {
        var keys = await apiKeyRepository.GetAllAsync(cancellationToken);
        return keys.Select(x => x.ToGetAllKeysResponseDto()).ToList();
    }

    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerTool(Name = "keys_get_by_id", Title = "Get one API key",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Returns one API key with all fields. The key value is never shown, only a short preview.
        Find the id with keys_get_all first.
        Access: Master key only.
        Errors: 404 if the id doesn't exist.
        API: GET /api/Keys/GetById/{id}
        """)]
    public async Task<GetByIdKeysResponseDto> GetById(
        [Description("The key's id (GUID) from keys_get_all.")] Guid id,
        CancellationToken cancellationToken)
    {
        var key = await apiKeyRepository.GetByIdAsync(id, cancellationToken)
            ?? throw McpErrors.NotFound($"API key {id} doesn't exist. Find valid ids with keys_get_all.");
        return key.ToGetByIdKeysResponseDto();
    }

    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerTool(Name = "keys_create", Title = "Create an API key",
        ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Creates an API key and returns the raw key in the field key, together with the key's other fields.
        Creates a new key every time, also with the same name. Check with keys_get_all first if it might exist.
        The raw key is shown only this one time and can't be retrieved later. Give it directly to the user.
        Access: Master key only.
        Errors: 400 on invalid input.
        API: POST /api/Keys/Create
        """)]
    public async Task<CreateKeysResponseDto> Create(
        [Description("The new key's name, contact and optional expiry time.")] CreateKeysRequestDto request,
        CancellationToken cancellationToken)
    {
        McpValidation.Validate(request);
        var issued = await apiKeyRepository.CreateAsync(request.ToCreateApiKeyDto(), cancellationToken);
        return issued.ToCreateKeysResponseDto();
    }

    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerTool(Name = "keys_update", Title = "Update an API key",
        ReadOnly = false, Destructive = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Updates an API key and returns it. The key value doesn't change.
        Overwrites all fields, so get the key with keys_get_by_id first and send the fields you don't want to change unchanged.
        isActive: false disables the key immediately, both in the API and in MCP.
        Access: Master key only.
        Errors: 400 on invalid input, 404 if the id doesn't exist.
        API: PUT /api/Keys/Update/{id}
        """)]
    public async Task<UpdateKeysResponseDto> Update(
        [Description("The key's id (GUID) from keys_get_all.")] Guid id,
        [Description("All the key's fields. Fields left out are cleared.")] UpdateKeysRequestDto request,
        CancellationToken cancellationToken)
    {
        McpValidation.Validate(request);
        var key = await apiKeyRepository.UpdateAsync(id, request.ToUpdateApiKeyDto(), cancellationToken)
            ?? throw McpErrors.NotFound($"API key {id} doesn't exist. Find valid ids with keys_get_all.");
        return key.ToUpdateKeysResponseDto();
    }

    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerTool(Name = "keys_delete", Title = "Delete an API key",
        ReadOnly = false, Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("""
        Deletes an API key permanently. It stops working immediately, both in the API and in MCP.
        Can't be undone. Confirm with the user before the call. To disable a key temporarily, use keys_update with isActive: false instead.
        Access: Master key only.
        Errors: 404 if the id doesn't exist.
        API: DELETE /api/Keys/Delete/{id}
        """)]
    public async Task<string> Delete(
        [Description("The key's id (GUID) from keys_get_all.")] Guid id,
        CancellationToken cancellationToken) =>
        await apiKeyRepository.DeleteAsync(id, cancellationToken)
            ? $"API key {id} has been deleted."
            : throw McpErrors.NotFound($"API key {id} doesn't exist. Find valid ids with keys_get_all.");

    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerTool(Name = "keys_rollover", Title = "Roll over an API key",
        ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Gives an API key a new value and returns the new raw key in the field key.
        Find the id with keys_get_all first. The old value stops working immediately, both in the API and in MCP, so confirm with the user before the call.
        The raw key is shown only this one time. Give it directly to the user.
        Access: Master key only.
        Errors: 404 if the id doesn't exist.
        API: POST /api/Keys/Rollover/{id}
        """)]
    public async Task<RolloverKeysResponseDto> Rollover(
        [Description("The key's id (GUID) from keys_get_all.")] Guid id,
        CancellationToken cancellationToken)
    {
        var issued = await apiKeyRepository.RolloverAsync(id, cancellationToken)
            ?? throw McpErrors.NotFound($"API key {id} doesn't exist. Find valid ids with keys_get_all.");
        return issued.ToRolloverKeysResponseDto();
    }
}

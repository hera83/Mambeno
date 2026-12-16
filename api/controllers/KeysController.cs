using api.Dtos.Keys;
using api.Infrastructure.Authentication;
using api.Repositories.ApiKeys.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
[Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
public class KeysController(IApiKeyRepository apiKeyRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ApiKeyResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var keys = await apiKeyRepository.GetAllAsync(cancellationToken);
        return Ok(keys.Select(x => x.ToApiKeyResponseDto()).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiKeyResponseDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var key = await apiKeyRepository.GetByIdAsync(id, cancellationToken);
        return key is null ? NotFound() : Ok(key.ToApiKeyResponseDto());
    }

    [HttpPost]
    public async Task<ActionResult<ApiKeyCreatedResponseDto>> Create(
        CreateApiKeyRequestDto request,
        CancellationToken cancellationToken)
    {
        var issued = await apiKeyRepository.CreateAsync(request.ToCreateApiKeyDto(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = issued.ApiKey.Id }, issued.ToApiKeyCreatedResponseDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiKeyResponseDto>> Update(
        Guid id,
        UpdateApiKeyRequestDto request,
        CancellationToken cancellationToken)
    {
        var key = await apiKeyRepository.UpdateAsync(id, request.ToUpdateApiKeyDto(), cancellationToken);
        return key is null ? NotFound() : Ok(key.ToApiKeyResponseDto());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await apiKeyRepository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/rollover")]
    public async Task<ActionResult<ApiKeyCreatedResponseDto>> Rollover(Guid id, CancellationToken cancellationToken)
    {
        var issued = await apiKeyRepository.RolloverAsync(id, cancellationToken);
        return issued is null ? NotFound() : Ok(issued.ToApiKeyCreatedResponseDto());
    }
}

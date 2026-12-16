using api.Dtos.Keys;
using api.Infrastructure.Authentication;
using api.Repositories.ApiKeys.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
[Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
public class KeysController(IApiKeyRepository apiKeyRepository) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get all API keys, sorted by name. The key values are never shown.")]
    public async Task<ActionResult<List<GetAllKeysResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var keys = await apiKeyRepository.GetAllAsync(cancellationToken);
        return Ok(keys.Select(x => x.ToGetAllKeysResponseDto()).ToList());
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get a single API key. The key value is never shown.")]
    [ProducesResponseType<GetByIdKeysResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<GetByIdKeysResponseDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var key = await apiKeyRepository.GetByIdAsync(id, cancellationToken);
        return key is null ? NotFound() : Ok(key.ToGetByIdKeysResponseDto());
    }

    [HttpPost]
    [EndpointSummary("Create an API key.")]
    [EndpointDescription("The raw key is returned in the field key. It is shown only in this response.")]
    [ProducesResponseType<CreateKeysResponseDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CreateKeysResponseDto>> Create(CreateKeysRequestDto request, CancellationToken cancellationToken)
    {
        var issued = await apiKeyRepository.CreateAsync(request.ToCreateApiKeyDto(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = issued.ApiKey.Id }, issued.ToCreateKeysResponseDto());
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update an API key.")]
    [EndpointDescription("Overwrites all fields. isActive: false disables the key immediately.")]
    [ProducesResponseType<UpdateKeysResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<UpdateKeysResponseDto>> Update(Guid id, UpdateKeysRequestDto request, CancellationToken cancellationToken)
    {
        var key = await apiKeyRepository.UpdateAsync(id, request.ToUpdateApiKeyDto(), cancellationToken);
        return key is null ? NotFound() : Ok(key.ToUpdateKeysResponseDto());
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete an API key. It stops working immediately.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await apiKeyRepository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("{id:guid}")]
    [EndpointSummary("Give an API key a new value.")]
    [EndpointDescription("The old value stops working immediately. The new raw key is returned in the field key and is shown only in this response.")]
    [ProducesResponseType<RolloverKeysResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<RolloverKeysResponseDto>> Rollover(Guid id, CancellationToken cancellationToken)
    {
        var issued = await apiKeyRepository.RolloverAsync(id, cancellationToken);
        return issued is null ? NotFound() : Ok(issued.ToRolloverKeysResponseDto());
    }
}

using Microsoft.AspNetCore.Mvc;

using Saywell.Api.Dtos;
using Saywell.Api.Services;

namespace Saywell.Api.Controllers;

[ApiController]
[Route("api/proverbs")]
public class ProverbsController : ControllerBase
{
  private readonly ProverbService _proverbService;

  public ProverbsController(ProverbService proverbService)
  {
    _proverbService = proverbService;
  }

  [HttpGet]
  [ProducesResponseType<IReadOnlyList<ProverbResponse>>(
    StatusCodes.Status200OK)]
  public async Task<ActionResult<IReadOnlyList<ProverbResponse>>> GetAll(
  CancellationToken cancellationToken)
  {
    var proverbs = await _proverbService.GetAllAsync(
      cancellationToken);

    return Ok(proverbs);
  }

  [HttpGet("{id:guid}", Name = "GetProverbById")]
  [ProducesResponseType<ProverbResponse>(
  StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<ProverbResponse>> GetById(
  [FromRoute] Guid id,
  CancellationToken cancellationToken)
  {
    var proverb = await _proverbService.GetByIdAsync(
      id,
      cancellationToken);

    if (proverb is null)
    {
      return NotFound();
    }

    return Ok(proverb);
  }

  [HttpPost]
  [ProducesResponseType<ProverbResponse>(
  StatusCodes.Status201Created)]
  [ProducesResponseType<ValidationProblemDetails>(
  StatusCodes.Status400BadRequest)]
  public async Task<ActionResult<ProverbResponse>> Create(
  [FromBody] CreateProverbRequest request,
  CancellationToken cancellationToken)
  {
    var proverb = await _proverbService.CreateAsync(
      request,
      cancellationToken);

    return CreatedAtRoute(
      "GetProverbById",
      new { id = proverb.Id },
      proverb);
  }

  [HttpPut("{id:guid}")]
  [ProducesResponseType<ProverbResponse>(
  StatusCodes.Status200OK)]
  [ProducesResponseType<ValidationProblemDetails>(
  StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<ProverbResponse>> Update(
  [FromRoute] Guid id,
  [FromBody] UpdateProverbRequest request,
  CancellationToken cancellationToken)
  {
    var proverb = await _proverbService.UpdateAsync(
      id,
      request,
      cancellationToken);

    if (proverb is null)
    {
      return NotFound();
    }

    return Ok(proverb);
  }

  [HttpDelete("{id:guid}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Delete(
  [FromRoute] Guid id,
    CancellationToken cancellationToken)
  {
    var deleted = await _proverbService.DeleteAsync(
      id,
      cancellationToken);

    if (!deleted)
    {
      return NotFound();
    }

    return NoContent();
  }

  [HttpGet("random")]
  [ProducesResponseType<ProverbResponse>(
  StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<ProverbResponse>> GetRandom(
  [FromQuery] string? category,
  CancellationToken cancellationToken)
  {
    var proverb = await _proverbService.GetRandomAsync(
      category,
      cancellationToken);

    if (proverb is null)
    {
      return NotFound();
    }

    return Ok(proverb);
  }
}
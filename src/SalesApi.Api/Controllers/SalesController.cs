using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesApi.Api.Auth;
using SalesApi.Application.DTOs;
using SalesApi.Application.UseCases;

namespace SalesApi.Api.Controllers;

[ApiController]
[Route("sales")]
[Authorize]
public sealed class SalesController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Start(
        [FromBody] StartSaleRequest request,
        [FromServices] StartSaleUseCase useCase,
        CancellationToken ct)
    {
        var buyer = CurrentUser.Id(User);
        var response = await useCase.ExecuteAsync(buyer, request, ct);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(
        Guid id,
        [FromServices] CompleteSaleUseCase useCase,
        CancellationToken ct)
    {
        var user = CurrentUser.Id(User);
        var response = await useCase.ExecuteAsync(user, id, ct);
        return Ok(response);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromServices] CancelSaleUseCase useCase,
        CancellationToken ct)
    {
        var user = CurrentUser.Id(User);
        var response = await useCase.ExecuteAsync(user, id, ct);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromServices] GetSaleUseCase useCase,
        CancellationToken ct)
    {
        var response = await useCase.ExecuteAsync(id, ct);
        return Ok(response);
    }
}

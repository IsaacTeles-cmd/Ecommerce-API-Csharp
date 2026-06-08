using System.Security.Claims;
using EcommerceApi.Application.DTOs;
using EcommerceApi.Application.Features.Orders.Commands;
using EcommerceApi.Application.Features.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator) => _mediator = mediator;

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Lista os pedidos do usuário autenticado.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders()
    {
        var result = await _mediator.Send(new GetOrdersByUserQuery(CurrentUserId));
        return Ok(result);
    }

    /// <summary>Cria um novo pedido para o usuário autenticado.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var command = new CreateOrderCommand(CurrentUserId, request.Items);
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetOrders), new { id }, new { id });
    }

    /// <summary>Cancela um pedido pendente do usuário autenticado.</summary>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CancelOrder(Guid id)
    {
        await _mediator.Send(new CancelOrderCommand(id, CurrentUserId));
        return NoContent();
    }
}
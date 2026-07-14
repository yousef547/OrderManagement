using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Features.Orders.Commands.CreateOrder;
using OrderManagement.Application.Features.Orders.Commands.DeleteOrder;
using OrderManagement.Application.Features.Orders.Commands.UpdateOrder;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Features.Orders.Queries.GetOrderById;
using OrderManagement.Application.Features.Orders.Queries.GetOrders;
using OrderManagement.Application.Features.Orders.Queries.SearchOrders;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> GetOrders([FromQuery] GetOrdersQuery query, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(query, cancellationToken).ConfigureAwait(false);

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetOrderByIdQuery(id), cancellationToken).ConfigureAwait(false);

        return ToActionResult(response);
    }



    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> SearchOrders([FromQuery] SearchOrdersQuery query, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(query, cancellationToken).ConfigureAwait(false);

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Create([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken).ConfigureAwait(false);

        if (!response.Succeeded)
        {
            return ToActionResult(response);
        }

        return CreatedAtAction(nameof(GetById), new { id = response.Data!.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Update(Guid id, [FromBody] UpdateOrderRequest request, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest(ApiResponse<OrderDto>.Failure("Order id is required."));
        }

        var command = new UpdateOrderCommand(id, request.NewItems, request.RemovedItemIds, request.DiscountType, request.DiscountValue);
        var response = await _mediator.Send(command, cancellationToken).ConfigureAwait(false);

        return ToActionResult(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new DeleteOrderCommand(id), cancellationToken).ConfigureAwait(false);

        if (!response.Succeeded)
        {
            return ToActionResult(response);
        }

        return NoContent();
    }

    private ActionResult<ApiResponse<T>> ToActionResult<T>(ApiResponse<T> response)
    {
        if (response.Succeeded)
        {
            return Ok(response);
        }

        return IsNotFound(response) ? NotFound(response) : BadRequest(response);
    }

    private static bool IsNotFound<T>(ApiResponse<T> response)
    {
        return response.Message?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true;
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Features.Customers.Commands.CreateCustomer;
using OrderManagement.Application.Features.Customers.Commands.DeleteCustomer;
using OrderManagement.Application.Features.Customers.Commands.UpdateCustomer;
using OrderManagement.Application.Features.Customers.DTOs;
using OrderManagement.Application.Features.Customers.Queries.GetCustomerById;
using OrderManagement.Application.Features.Customers.Queries.GetCustomers;
using OrderManagement.Application.Features.Orders.DTOs;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CustomerDto>>>> GetCustomers(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetCustomersQuery(), cancellationToken).ConfigureAwait(false);

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetCustomerByIdQuery(id), cancellationToken).ConfigureAwait(false);

        return ToActionResult(response);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Create([FromBody] CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new CreateCustomerCommand(request.Name, request.Email), cancellationToken).ConfigureAwait(false);

        if (!response.Succeeded)
        {
            return ToActionResult(response);
        }

        return CreatedAtAction(nameof(GetById), new { id = response.Data!.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Update(Guid id, [FromBody] UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest(ApiResponse<CustomerDto>.Failure("Customer id is required."));
        }

        var response = await _mediator.Send(new UpdateCustomerCommand(id, request.Name, request.Email), cancellationToken).ConfigureAwait(false);

        return ToActionResult(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new DeleteCustomerCommand(id), cancellationToken).ConfigureAwait(false);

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

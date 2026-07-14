using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;

namespace OrderManagement.Application.Features.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommand(Guid Id) : IRequest<ApiResponse<bool>>;

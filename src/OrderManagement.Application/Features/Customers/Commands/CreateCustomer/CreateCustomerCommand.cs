using MediatR;
using OrderManagement.Application.Features.Customers.DTOs;
using OrderManagement.Application.Features.Orders.DTOs;

namespace OrderManagement.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(string Name, string Email) : IRequest<ApiResponse<CustomerDto>>;

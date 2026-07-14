using MediatR;
using OrderManagement.Application.Features.Customers.DTOs;
using OrderManagement.Application.Features.Orders.DTOs;

namespace OrderManagement.Application.Features.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery : IRequest<ApiResponse<IReadOnlyList<CustomerDto>>>;

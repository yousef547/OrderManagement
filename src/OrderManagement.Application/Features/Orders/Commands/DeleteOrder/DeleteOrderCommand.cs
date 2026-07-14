using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;

namespace OrderManagement.Application.Features.Orders.Commands.DeleteOrder;

public sealed record DeleteOrderCommand(Guid Id) : IRequest<ApiResponse<bool>>;

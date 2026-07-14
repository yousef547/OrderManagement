using AutoMapper;
using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;
using OrderManagement.Domain.Specifications;

namespace OrderManagement.Application.Features.Orders.Queries.GetOrderById;

public sealed class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, ApiResponse<OrderDto>>
{
    private readonly IMapper _mapper;
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdQueryHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var specification = new GetOrderByIdSpecification(request.Id);
        var order = await _orderRepository.FirstOrDefaultAsync(specification, cancellationToken).ConfigureAwait(false);

        if (order is null)
        {
            return ApiResponse<OrderDto>.NotFound("Order was not found.");
        }

        var dto = _mapper.Map<OrderDto>(order);

        return ApiResponse<OrderDto>.Success(dto);
    }
}

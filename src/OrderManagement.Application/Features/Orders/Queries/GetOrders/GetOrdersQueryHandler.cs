using AutoMapper;
using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;
using OrderManagement.Domain.Specifications;

namespace OrderManagement.Application.Features.Orders.Queries.GetOrders;

public sealed class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, ApiResponse<PagedResult<OrderDto>>>
{
    private readonly IMapper _mapper;
    private readonly IOrderRepository _orderRepository;

    public GetOrdersQueryHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PagedResult<OrderDto>>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 200);
        var specification = new GetOrdersSpecification(page, pageSize, request.Status, request.SortBy, request.SortDescending);
        var countSpecification = new GetOrdersSpecification(page, pageSize, request.Status, request.SortBy, request.SortDescending, false);

        var orders = await _orderRepository.ListAsync(specification, cancellationToken).ConfigureAwait(false);
        var totalCount = await _orderRepository.CountAsync(countSpecification, cancellationToken).ConfigureAwait(false);
        var items = _mapper.Map<IReadOnlyList<OrderDto>>(orders);
        var result = new PagedResult<OrderDto>(items, page, pageSize, totalCount);

        return ApiResponse<PagedResult<OrderDto>>.Success(result);
    }
}

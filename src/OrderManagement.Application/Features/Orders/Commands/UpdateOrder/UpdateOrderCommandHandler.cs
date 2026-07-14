using AutoMapper;
using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Specifications;

namespace OrderManagement.Application.Features.Orders.Commands.UpdateOrder;

public sealed class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, ApiResponse<OrderDto>>
{
    private readonly IMapper _mapper;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<OrderDto>> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var specification = new GetOrderByIdSpecification(request.Id);
        var order = await _orderRepository.FirstOrDefaultAsync(specification, cancellationToken).ConfigureAwait(false);

        if (order is null)
        {
            return ApiResponse<OrderDto>.NotFound("Order was not found.");
        }

        foreach (var itemId in request.RemovedItemIds)
        {
            order.RemoveItem(itemId);
        }

        foreach (var item in request.NewItems)
        {
            order.AddItem(item.ProductName, item.Quantity, item.UnitPrice);
        }

        if (request.DiscountType != DiscountType.None || request.DiscountValue > 0)
        {
            order.ApplyDiscount(request.DiscountType, request.DiscountValue);
        }
        else
        {
            order.ApplyDiscount(DiscountType.None, 0);
        }

        _orderRepository.Update(order);
        await _unitOfWork.CommitAsync(cancellationToken).ConfigureAwait(false);

        var dto = _mapper.Map<OrderDto>(order);

        return ApiResponse<OrderDto>.Success(dto, "Order updated successfully.");
    }
}

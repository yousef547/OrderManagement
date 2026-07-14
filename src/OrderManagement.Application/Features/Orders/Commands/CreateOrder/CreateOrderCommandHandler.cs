using AutoMapper;
using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Factories;

namespace OrderManagement.Application.Features.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ApiResponse<OrderDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(
        ICustomerRepository customerRepository,
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _customerRepository = customerRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<OrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);

        if (customer is null)
        {
            return ApiResponse<OrderDto>.NotFound("Customer was not found.");
        }

        var order = OrderFactory.Create(customer);

        foreach (var item in request.Items)
        {
            order.AddItem(item.ProductName, item.Quantity, item.UnitPrice);
        }

        if (request.DiscountType != DiscountType.None || request.DiscountValue > 0)
        {
            order.ApplyDiscount(request.DiscountType, request.DiscountValue);
        }

        await _orderRepository.AddAsync(order, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.CommitAsync(cancellationToken).ConfigureAwait(false);

        var dto = _mapper.Map<OrderDto>(order);

        return ApiResponse<OrderDto>.Success(dto, "Order created successfully.");
    }
}

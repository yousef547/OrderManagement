using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;

namespace OrderManagement.Application.Features.Orders.Commands.DeleteOrder;

public sealed class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, ApiResponse<bool>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);

        if (order is null)
        {
            return ApiResponse<bool>.NotFound("Order was not found.");
        }

        _orderRepository.Delete(order);
        await _unitOfWork.CommitAsync(cancellationToken).ConfigureAwait(false);

        return ApiResponse<bool>.Success(true, "Order deleted successfully.");
    }
}

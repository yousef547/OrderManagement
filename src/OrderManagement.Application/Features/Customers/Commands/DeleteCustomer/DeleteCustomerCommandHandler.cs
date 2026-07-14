using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;

namespace OrderManagement.Application.Features.Customers.Commands.DeleteCustomer;

public sealed class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, ApiResponse<bool>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);

        if (customer is null)
        {
            return ApiResponse<bool>.NotFound("Customer was not found.");
        }

        _customerRepository.Delete(customer);
        await _unitOfWork.CommitAsync(cancellationToken).ConfigureAwait(false);

        return ApiResponse<bool>.Success(true, "Customer deleted successfully.");
    }
}

using AutoMapper;
using MediatR;
using OrderManagement.Application.Features.Customers.DTOs;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;

namespace OrderManagement.Application.Features.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, ApiResponse<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<CustomerDto>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);

        if (customer is null)
        {
            return ApiResponse<CustomerDto>.NotFound("Customer was not found.");
        }

        var emailOwner = await _customerRepository.GetByEmailAsync(request.Email, cancellationToken).ConfigureAwait(false);

        if (emailOwner is not null && emailOwner.Id != request.Id)
        {
            return ApiResponse<CustomerDto>.Failure("Customer email already exists.");
        }

        customer.Rename(request.Name);
        customer.ChangeEmail(request.Email);

        _customerRepository.Update(customer);
        await _unitOfWork.CommitAsync(cancellationToken).ConfigureAwait(false);

        return ApiResponse<CustomerDto>.Success(_mapper.Map<CustomerDto>(customer), "Customer updated successfully.");
    }
}

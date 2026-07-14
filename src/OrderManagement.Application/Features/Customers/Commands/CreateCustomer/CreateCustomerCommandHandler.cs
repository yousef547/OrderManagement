using AutoMapper;
using MediatR;
using OrderManagement.Application.Features.Customers.DTOs;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Features.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, ApiResponse<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<CustomerDto>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        if (await _customerRepository.ExistsByEmailAsync(request.Email, cancellationToken).ConfigureAwait(false))
        {
            return ApiResponse<CustomerDto>.Failure("Customer email already exists.");
        }

        var customer = new Customer(request.Name, request.Email);

        await _customerRepository.AddAsync(customer, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.CommitAsync(cancellationToken).ConfigureAwait(false);

        return ApiResponse<CustomerDto>.Success(_mapper.Map<CustomerDto>(customer), "Customer created successfully.");
    }
}

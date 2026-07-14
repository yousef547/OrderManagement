using AutoMapper;
using MediatR;
using OrderManagement.Application.Features.Customers.DTOs;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;

namespace OrderManagement.Application.Features.Customers.Queries.GetCustomerById;

public sealed class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, ApiResponse<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public GetCustomerByIdQueryHandler(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<CustomerDto>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken,x=>x.Orders).ConfigureAwait(false);

        if (customer is null)
        {
            return ApiResponse<CustomerDto>.NotFound("Customer was not found.");
        }
        var orders = _mapper.Map<List<OrderCustomerDto>>(customer.Orders);
        var customerInfo = _mapper.Map<CustomerDto>(customer);
         _mapper.Map<List<OrderCustomerDto>>(customer.Orders);
        return ApiResponse<CustomerDto>.Success(customerInfo);
    }
}

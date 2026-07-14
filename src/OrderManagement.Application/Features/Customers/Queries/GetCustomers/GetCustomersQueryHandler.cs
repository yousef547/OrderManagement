using AutoMapper;
using MediatR;
using OrderManagement.Application.Features.Customers.DTOs;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Application.Interfaces.Persistence;

namespace OrderManagement.Application.Features.Customers.Queries.GetCustomers;

public sealed class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, ApiResponse<IReadOnlyList<CustomerDto>>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public GetCustomersQueryHandler(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<IReadOnlyList<CustomerDto>>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var dto = _mapper.Map<IReadOnlyList<CustomerDto>>(customers);

        return ApiResponse<IReadOnlyList<CustomerDto>>.Success(dto);
    }
}

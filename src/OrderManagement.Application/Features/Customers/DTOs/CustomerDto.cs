namespace OrderManagement.Application.Features.Customers.DTOs;

public sealed record CustomerDto(Guid Id, string Name, string Email,List<OrderCustomerDto> orders);

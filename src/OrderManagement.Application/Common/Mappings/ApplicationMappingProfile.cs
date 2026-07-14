using AutoMapper;
using OrderManagement.Application.Features.Customers.DTOs;
using OrderManagement.Application.Features.Orders.Commands.CreateOrder;
using OrderManagement.Application.Features.Orders.Commands.UpdateOrder;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Common.Mappings;

public sealed class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Customer, CustomerDto>().ReverseMap();

        CreateMap<Order, OrderCustomerDto>().ReverseMap();

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(destination => destination.SubTotal, options => options.MapFrom(source => source.SubTotal));

        CreateMap<Order, OrderDto>()
            .ForMember(destination => destination.CustomerName, options => options.MapFrom(source => source.Customer == null ? null : source.Customer.Name))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.Items));

        CreateMap<OrderDto, Order>();
        CreateMap<CreateOrderCommand, Order>();
        CreateMap<UpdateOrderCommand, Order>();
    }
}

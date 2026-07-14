using FluentValidation;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Orders.Commands.UpdateOrder;

public sealed class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();

        RuleFor(command => command.NewItems)
            .NotNull();

        RuleFor(command => command.RemovedItemIds)
            .NotNull();

        RuleForEach(command => command.NewItems)
            .ChildRules(item =>
            {
                item.RuleFor(orderItem => orderItem.ProductName)
                    .NotEmpty()
                    .MaximumLength(200);

                item.RuleFor(orderItem => orderItem.Quantity)
                    .GreaterThan(0);

                item.RuleFor(orderItem => orderItem.UnitPrice)
                    .GreaterThan(0);
            });

        RuleFor(command => command.DiscountValue)
            .Equal(0)
            .When(command => command.DiscountType == DiscountType.None);

        RuleFor(command => command.DiscountValue)
            .InclusiveBetween(0.01m, 100m)
            .When(command => command.DiscountType == DiscountType.Percentage);

        RuleFor(command => command.DiscountValue)
            .GreaterThanOrEqualTo(0)
            .When(command => command.DiscountType == DiscountType.Fixed);

        RuleFor(command => command.DiscountValue)
            .Equal(0)
            .When(command => command.DiscountType == DiscountType.Vip);
    }
}

using FluentValidation;
using OrderItemsReserver.Application.DTOs;

namespace OrderItemsReserver.Application.Validators;

public class OrderDtoValidator : AbstractValidator<OrderDto>
{
    public OrderDtoValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.orderItems).NotEmpty();
        RuleForEach(x => x.orderItems).SetValidator(new OrderItemDtoValidator());
    }
}

public class OrderItemDtoValidator : AbstractValidator<OrderItemDto>
{
    public OrderItemDtoValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Units).GreaterThan(0);
    }
}

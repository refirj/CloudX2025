using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using OrderItemsReserver.Application.Contracts;
using OrderItemsReserver.Application.DTOs;
using OrderItemsReserver.Application.Mappers;

namespace OrderItemsReserver.Application.Services;
public class OrderProcessor : IOrderProcessor
{
    private readonly IValidator<OrderDto> _orderDtoValidator;
    private readonly IOrderRepository _orderRepository;

    public OrderProcessor(IValidator<OrderDto> orderDtoValidator,
                          IOrderRepository orderRepository,
                          INotificationService notificationService)
    {
        _orderDtoValidator = orderDtoValidator;
        _orderRepository = orderRepository;
    }
    public async Task ReserveOrdertemsAsync(OrderDto orderDTo)
    {
        var validationResult = _orderDtoValidator.Validate(orderDTo);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        var order = OrderMapper.ToDomain(orderDTo);
        await _orderRepository.SaveOrderItemsAsync(order).ConfigureAwait(false);
    }
}

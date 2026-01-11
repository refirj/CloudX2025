using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeliveryOrderProcessor.Application.Contracts;
using DeliveryOrderProcessor.Domain;

namespace DeliveryOrderProcessor.Application;
public class DeliveryProcessor : IOrderProcessor
{
    private readonly  IOrderRepository _orderRepository;
    public DeliveryProcessor(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }
    public async Task ReserveOrdertemsAsync(Order order)
    {
        await _orderRepository.SaveOrderItemsAsync(order).ConfigureAwait(false);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderItemsReserver.Domain;

namespace OrderItemsReserver.Application.Contracts;
public interface IOrderRepository
{
    Task SaveOrderItemsAsync(Order order);
}

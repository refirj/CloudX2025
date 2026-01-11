using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderItemsReserver.Domain;

namespace OrderItemsReserver.Application.Contracts;
public interface INotificationService
{
    Task SendNotificationAsync(Order order);
}

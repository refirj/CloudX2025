using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeliveryOrderProcessor.Domain;

namespace DeliveryOrderProcessor.Application.Contracts;
public interface IOrderProcessor
{
    Task ReserveOrdertemsAsync(Order order);
}

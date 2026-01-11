using System.Threading.Tasks;
using DeliveryOrderProcessor.Domain;

namespace DeliveryOrderProcessor.Application.Contracts;
public interface IOrderRepository
{
    Task SaveOrderItemsAsync(Order order);
}

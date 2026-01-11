using System;
using System.Threading.Tasks;
using DeliveryOrderProcessor.Application.Contracts;
using DeliveryOrderProcessor.Domain;
using Microsoft.Azure.Cosmos;
using Newtonsoft.Json;

namespace DeliveryOrderProcessor.Infrastructure;
public class ComsosOrderRepository : IOrderRepository
{
    private readonly CosmosClient _cosmosclient;
    public ComsosOrderRepository(CosmosClient cosmosclient)
    {
        _cosmosclient = cosmosclient;    
    }

    public async Task SaveOrderItemsAsync(Order order)
    {
        Database database = await _cosmosclient.CreateDatabaseIfNotExistsAsync("ReserveOrder");
        Container container = await database.CreateContainerIfNotExistsAsync("OrderDetails", "/id");
        var createdItem = await container.CreateItemAsync<Order>(order, new PartitionKey(order.Id));
    }
}

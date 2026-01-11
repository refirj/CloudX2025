using System;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using System.Text;
using OrderItemsReserver.Application.Contracts;
using System.Text.Json;
using OrderItemsReserver.Application.DTOs;
using System.Threading.Tasks;

namespace OrderItemsReserver.Functions;
    public class ReserveOrderItemsFunction
    {
       private readonly ILogger _logger;
       private readonly IOrderProcessor _orderProcessor;

       public ReserveOrderItemsFunction(ILogger logger,
                                        IOrderProcessor orderProcessor)
       {
            _logger = logger;
            _orderProcessor = orderProcessor;
       }

       [FunctionName("ReserveOrderItemsFunction")]
       public async Task Run([ServiceBusTrigger("itemreservesb", Connection = "SbConnString")] ServiceBusReceivedMessage message)
       {
         _logger.LogInformation($"Oder received");
         var orderdto = JsonSerializer.Deserialize<OrderDto>(message.Body);
         await _orderProcessor.ReserveOrdertemsAsync(orderdto).ConfigureAwait(false);
         _logger.LogInformation($"Oder Processing Completed");
       }
    }

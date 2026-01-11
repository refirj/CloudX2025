using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using DeliveryOrderProcessor.Application.Contracts;
using DeliveryOrderProcessor.Domain;
using System.Web.Http;

namespace DeliveryOrderProcessor.Functions;
 public class ProcessDeliveryFunction
 {
    private readonly ILogger<ProcessDeliveryFunction> _logger;
    private readonly IOrderProcessor _deliveryProcessor;
    public ProcessDeliveryFunction(ILogger<ProcessDeliveryFunction> logger,
                                   IOrderProcessor deliveryProcessor)
    {
       _logger = logger;
       _deliveryProcessor = deliveryProcessor;
    }

    [FunctionName("ProcessDeliveryFunction")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)] HttpRequest req,
        ILogger log)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        try
        {
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var order = JsonSerializer.Deserialize<Order>(requestBody);
            await _deliveryProcessor.ReserveOrdertemsAsync(order).ConfigureAwait(false);
            return new OkObjectResult("Order Processed Successfully");
        }
        catch (Exception)
        {
            return new InternalServerErrorResult();
        }
    }
 }

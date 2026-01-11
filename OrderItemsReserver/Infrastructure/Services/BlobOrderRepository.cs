using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderItemsReserver.Application.Contracts;
using OrderItemsReserver.Application.Mappers;
using OrderItemsReserver.Domain;
using OrderItemsReserver.Infrastructure.Configs;
using Polly;
using Polly.Contrib.WaitAndRetry;

namespace OrderItemsReserver.Infrastructure.Services;
public class BlobOrderRepository : IOrderRepository
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly BlobContainerClient _containerClient;
    private BlobClient _blobClient;
    private readonly BlobServiceConfig _config;
    private readonly ILogger<BlobOrderRepository> _logger;
    private readonly INotificationService _notificationService;
    public BlobOrderRepository(BlobServiceClient blobServiceClient,
                               IOptions<BlobServiceConfig> options,
                               ILogger<BlobOrderRepository> logger,
                               INotificationService notificationService)
    {
        _blobServiceClient = blobServiceClient;
        _logger = logger;
        _config = options.Value;
        _containerClient = _blobServiceClient.GetBlobContainerClient(_config.ContainerName);
        _notificationService = notificationService;
    }

    public async Task SaveOrderItemsAsync(Order order)
    {
         var reserveItems = OrderMapper.ToBlobModel(order);
         var retrypolicy = Policy
                 .Handle<Azure.RequestFailedException>()
                 .WaitAndRetryAsync(Backoff.DecorrelatedJitterBackoffV2(TimeSpan.FromSeconds(1), _config.RetryCount),
                                   (result, timespan, count, context) => _logger.LogInformation($"Retrying count is ({count})...."));
        try
        {
            using var stream = new MemoryStream();
            await JsonSerializer.SerializeAsync(stream, reserveItems);
            stream.Position = 0;
            await retrypolicy
             .ExecuteAsync(() => _containerClient.UploadBlobAsync($"Order/{order.BuyerID}/{order.Id}", stream));
        }
        catch (Exception)
        {
            _logger.LogInformation("executing fallback -- Sending email");
            await _notificationService.SendNotificationAsync(order).ConfigureAwait(false);
        }
    }
}

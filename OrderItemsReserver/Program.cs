using System;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Tasks;
using OrderItemsReserver.Infrastructure.Configs;
using OrderItemsReserver.Application.Contracts;
using OrderItemsReserver.Application.Services;
using OrderItemsReserver.Infrastructure.Services;

namespace OrderItemsReserver;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host
          .CreateDefaultBuilder(args)
          .ConfigureAppConfiguration((hostingContext, configBuilder) =>
          {
              var env = hostingContext.HostingEnvironment;

          })
          .ConfigureServices((appBuilder, services) =>
          {
              var configuration = new ConfigurationBuilder()
                              .SetBasePath(Environment.CurrentDirectory)
                              .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
                              .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                              .AddEnvironmentVariables()
                              .Build();

              services.Configure<BlobServiceConfig>(opt => configuration.GetSection("ReserveOrderService").Bind(opt));
              services.Configure<EmailServiceConfig>(opt => configuration.GetSection("SendEmailService").Bind(opt));
              services.AddOptions();

              services.AddAzureClients(builder =>
              {
                  builder.AddBlobServiceClient(configuration.GetSection("BlobConnectionString"));
              });
              services.AddHttpClient("SendEmail", options =>
              {
                  options.BaseAddress = new System.Uri(configuration.GetSection("LogicAppURI").Value);
              });
              services.AddScoped<IOrderProcessor, OrderProcessor>();
              services.AddScoped<IOrderRepository, BlobOrderRepository>();
              services.AddScoped<INotificationService, EmailNotificationService>();
          });

        await builder.Build().RunAsync();
    }
}

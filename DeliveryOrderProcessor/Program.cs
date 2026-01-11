using System;
using System.Threading.Tasks;
using DeliveryOrderProcessor.Application;
using DeliveryOrderProcessor.Application.Contracts;
using DeliveryOrderProcessor.Infrastructure;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace DeliveryOrderProcessor;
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

              // var  = appBuilder.Configuration;
              var configuration = new ConfigurationBuilder()
                              .SetBasePath(Environment.CurrentDirectory)
                              .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
                              .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                              .AddEnvironmentVariables()
                              .Build();
              services.AddOptions();
              services.AddScoped<IOrderProcessor, DeliveryProcessor>();
              services.AddScoped<IOrderRepository, ComsosOrderRepository>();

              services.AddSingleton<CosmosClient>(serviceProvider =>
              {

                  string key = configuration.GetSection("CosmosKey").Value;
                  return new CosmosClient(key);

              });

          });

        await builder.Build().RunAsync();
    }
}

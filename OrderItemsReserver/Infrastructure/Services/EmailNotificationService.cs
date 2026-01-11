using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OrderItemsReserver.Application.Contracts;
using OrderItemsReserver.Application.DTOs;
using OrderItemsReserver.Domain;
using OrderItemsReserver.Infrastructure.Configs;

namespace OrderItemsReserver.Infrastructure.Services;
public class EmailNotificationService : INotificationService
{
    private readonly HttpClient _namedClient;
    private readonly EmailServiceConfig _emailServiceConfig;

    public EmailNotificationService(IOptions<EmailServiceConfig> options,
                         IHttpClientFactory httpClientFactory)
    {
        _emailServiceConfig = options.Value;
        _namedClient = httpClientFactory.CreateClient("SendEmail");

    }
    public async Task SendNotificationAsync(Order order)
    {
        var emailTemplate =  GenerateEmailTemplate(order);
        await PostEmailAsync(emailTemplate).ConfigureAwait(false);
    }

    private EmailTemplate GenerateEmailTemplate(Order payload)
    {
        var emailTemplate = new EmailTemplate
        {
            ToAddress = _emailServiceConfig.EmailToAddress,
            Subject = $"{_emailServiceConfig.EmailSubject} {payload.Id}"
        };

        var emailBodyBuilder = new StringBuilder();
        emailBodyBuilder.AppendLine($"A new order with ID- <b>{payload.Id}</b> has been Created by user <b>{payload.BuyerID}</b><br>");
        emailBodyBuilder.AppendLine("<br>Please find the order details below<br><br>");
        emailBodyBuilder.AppendLine("<table style=\"width:100%\" border=\"3\"><tr><th>Product ID</th><th>Product Name</th><th>Units</th></tr><tbody>");

        foreach (var item in payload.ReserveItems)
        {
            emailBodyBuilder.AppendLine($"<tr><td>{item.CatalogItemId}</td><td>{item.ProductName}</td><td>{item.Units}</td></tr>");
        }

        emailBodyBuilder.AppendLine("</tbody></table>");
        emailTemplate.Body = emailBodyBuilder.ToString();

        return emailTemplate;
    }

    private async Task PostEmailAsync(EmailTemplate template)
    {
        var jsonitem = JsonConvert.SerializeObject(template);
        var payload = new StringContent(jsonitem, Encoding.UTF8, "application/json");
        await _namedClient.PostAsync(_namedClient.BaseAddress,
                                            payload);
    }
}

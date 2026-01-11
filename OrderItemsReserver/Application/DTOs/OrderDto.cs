using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OrderItemsReserver.Application.DTOs;
public record OrderDto
{
    public Guid Id { get; set; }

    [JsonPropertyName("BuyerID")]
    public string? BuyerID { get; set; }

    [JsonPropertyName("orderItems")]
    public readonly IEnumerable<OrderItemDto> orderItems = new List<OrderItemDto>();
}

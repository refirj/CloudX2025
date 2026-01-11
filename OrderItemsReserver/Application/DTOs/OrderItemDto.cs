using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace OrderItemsReserver.Application.DTOs;
public record OrderItemDto
{
    public int Id { get; set; }

    [JsonProperty(PropertyName = "PictureUri")]
    public string PictureUri { get; set; }

    [JsonProperty(PropertyName = "CatalogItemId")]
    public string CatalogItemId { get; set; }

    [JsonProperty(PropertyName = "ProductName")]
    public string ProductName { get; set; }

    [JsonPropertyName("UnitPrice")]
    public string UnitPrice { get; set; }

    [JsonPropertyName("Units")]
    public int Units { get; set; }
}

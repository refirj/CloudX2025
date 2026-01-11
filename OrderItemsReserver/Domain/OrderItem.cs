using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace OrderItemsReserver.Domain;
public class OrderItem
{
    public int Id { get; set; }
    public string PictureUri { get; set; }
    public string CatalogItemId { get; set; }
    public string ProductName { get; set; }
    public string UnitPrice { get; set; }
    public int Units { get; set; }
}

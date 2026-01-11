using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using OrderItemsReserver.Application.DTOs;

namespace OrderItemsReserver.Domain;
public class Order
{
    public Guid Id { get; set; }

    public string? BuyerID { get; set; }

    public IEnumerable<OrderItem> ReserveItems = new List<OrderItem>();
}

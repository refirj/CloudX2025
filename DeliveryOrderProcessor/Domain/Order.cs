using System;
using System.Collections.Generic;

namespace DeliveryOrderProcessor.Domain;

public class Order
{
    public string Id { get; set; }
    public string BuyerID { get; set; }
    public Address ShipToAddress { get; set; }
    public Decimal Finalprice { get; set; }
    public  IEnumerable<OrderItem> Items = new List<OrderItem>();
}

namespace DeliveryOrderProcessor.Domain;
public class OrderItem
{
    public int Id { get; set; }
    public string UnitPrice { get; set; }
    public int Units { get; set; }
    public CatalogItemOrdered ItemOrdered { get; private set; }
}

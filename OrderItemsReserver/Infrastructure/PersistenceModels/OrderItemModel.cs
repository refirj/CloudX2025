using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderItemsReserver.Infrastructure.PersistenceModels;
public class OrderItemModel
{
    public int Id { get; set; }
    public string PictureUri { get; set; }
    public string CatalogItemId { get; set; }
    public string ProductName { get; set; }
    public string UnitPrice { get; set; }
    public int Units { get; set; }
}

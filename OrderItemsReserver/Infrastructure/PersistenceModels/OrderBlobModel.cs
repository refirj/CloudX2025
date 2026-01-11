using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderItemsReserver.Infrastructure.PersistenceModels;
public class OrderBlobModel
{
    public Guid Id { get; set; }

    public string? BuyerID { get; set; }

    public IEnumerable<OrderItemModel> ReserveItems = new List<OrderItemModel>();
}

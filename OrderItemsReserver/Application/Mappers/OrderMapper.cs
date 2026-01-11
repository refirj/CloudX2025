using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderItemsReserver.Application.DTOs;
using OrderItemsReserver.Domain;
using OrderItemsReserver.Infrastructure.PersistenceModels;

namespace OrderItemsReserver.Application.Mappers;
public static class OrderMapper
{
    public static Order ToDomain(OrderDto dto)
    {
        return new Order
        {
            Id = dto.Id,
            BuyerID = dto.BuyerID,
            ReserveItems = dto.orderItems.Select(i => new OrderItem {
                Id = i.Id,
                PictureUri = i.PictureUri,
                CatalogItemId = i.CatalogItemId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Units = i.Units,
            }).ToList()
        };
      }

    public static OrderBlobModel ToBlobModel(Order order)
    {
        return new OrderBlobModel
        {
            Id = order.Id,
            BuyerID = order.BuyerID,
            ReserveItems = order.ReserveItems.Select(i => new OrderItemModel
            {
                Id = i.Id,
                PictureUri = i.PictureUri,
                CatalogItemId = i.CatalogItemId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Units = i.Units,
            }).ToList()
        };
    }
}

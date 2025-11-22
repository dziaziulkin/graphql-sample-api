using Sample.Services.Orders.Contracts.Orders;
using Sample.Services.Orders.Domain.Orders;
using Sample.Services.Orders.Domain.ValueObjects;
using ContractOrderStatus = Sample.Services.Orders.Contracts.Orders.OrderStatus;
using DomainOrderStatus = Sample.Services.Orders.Domain.Orders.OrderStatus;

namespace Sample.Services.Orders.Mappings;

public static class OrderMappingExtensions
{
    public static DomainOrderStatus ToDomainStatus(this ContractOrderStatus status) => (DomainOrderStatus)status;

    public static OrderResponse ToOrderResponse(this Order order) =>
        new(
            order.Id.Value,
            order.UserId.Value,
            order.CreatedAt,
            (ContractOrderStatus)order.Status,
            order.Total,
            order.Items
                .Select(item => new OrderItemResponse(item.ProductId.Value, item.ProductName, item.Quantity, item.UnitPrice, item.LineTotal))
                .ToList());

    public static IReadOnlyCollection<OrderItem> ToDomainItems(this IEnumerable<OrderItemRequest> items) =>
        items.Select(item => OrderItem.Create(new ProductId(item.ProductId), item.ProductName, item.Quantity, item.UnitPrice))
            .ToList();
}

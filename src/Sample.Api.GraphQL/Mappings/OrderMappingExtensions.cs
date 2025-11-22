using Sample.Api.GraphQL.Orders;
using Sample.Services.Orders.Contracts.Orders;
using ContractOrderStatus = Sample.Services.Orders.Contracts.Orders.OrderStatus;

namespace Sample.Api.GraphQL.Mappings;

internal static class OrderMappingExtensions
{
    public static CreateOrderRequest ToContractRequest(this CreateOrderInput input) =>
        new()
        {
            Items = input.Items.Select(item => item.ToContract()).ToList()
        };

    public static UpdateOrderRequest ToContractRequest(this UpdateOrderInput input) =>
        new()
        {
            Status = (ContractOrderStatus)input.Status,
            Items = input.Items.Select(item => item.ToContract()).ToList()
        };

    public static Order ToGraphQLOrder(this OrderResponse response)
    {
        var items = response.Items.Select(item => item.ToGraphQL()).ToList();
        return new Order(response.Id, response.UserId, response.CreatedAt, (Orders.OrderStatus)response.Status, response.Total, items);
    }

    private static OrderItem ToGraphQL(this OrderItemResponse response) =>
        new(response.ProductId, response.ProductName, response.Quantity, response.UnitPrice, response.LineTotal);

    private static OrderItemRequest ToContract(this OrderItemInput input) =>
        new()
        {
            ProductId = input.ProductId,
            ProductName = input.ProductName,
            Quantity = input.Quantity,
            UnitPrice = input.UnitPrice
        };
}

using Sample.Services.Orders.Contracts.Returns;
using Sample.Services.Orders.Domain.Returns;
using Sample.Services.Orders.Domain.ValueObjects;
using ContractReturnStatus = Sample.Services.Orders.Contracts.Returns.ReturnStatus;
using DomainReturnStatus = Sample.Services.Orders.Domain.Returns.ReturnStatus;

namespace Sample.Services.Orders.Mappings;

public static class ReturnMappingExtensions
{
    public static DomainReturnStatus ToDomainStatus(this ContractReturnStatus status) => (DomainReturnStatus)status;

    public static ReturnResponse ToReturnResponse(this ReturnRequest request) =>
        new(
            request.Id.Value,
            request.OrderId.Value,
            request.CreatedAt,
            request.Reason,
            (ContractReturnStatus)request.Status,
            request.Items.Select(item => new ReturnItemResponse(item.ProductId.Value, item.Quantity)).ToList());

    public static IReadOnlyCollection<ReturnItem> ToDomainItems(this IEnumerable<ReturnItemRequest> items) =>
        items.Select(item => ReturnItem.Create(new ProductId(item.ProductId), item.Quantity)).ToList();
}

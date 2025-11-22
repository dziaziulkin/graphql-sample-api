using Sample.Api.GraphQL.Returns;
using Sample.Services.Orders.Contracts.Returns;
using ContractReturnStatus = Sample.Services.Orders.Contracts.Returns.ReturnStatus;

namespace Sample.Api.GraphQL.Mappings;

internal static class ReturnMappingExtensions
{
    public static CreateReturnRequest ToContractRequest(this CreateReturnInput input) =>
        new()
        {
            OrderId = input.OrderId,
            Reason = input.Reason ?? string.Empty,
            Items = (input.Items ?? []).Select(item => item.ToContract()).ToList()
        };

    public static UpdateReturnRequest ToContractRequest(this UpdateReturnInput input) =>
        new()
        {
            Status = (ContractReturnStatus)input.Status,
            Reason = input.Reason,
            Items = (input.Items ?? []).Select(item => item.ToContract()).ToList()
        };

    public static Return ToGraphQLReturn(this ReturnResponse response)
    {
        var items = response.Items.Select(item => item.ToGraphQL()).ToList();
        return new Return(
            response.Id,
            response.OrderId,
            response.CreatedAt,
            response.Reason,
            (Returns.ReturnStatus)response.Status,
            items);
    }

    private static ReturnItem ToGraphQL(this ReturnItemResponse response) =>
        new(response.ProductId, response.Quantity);

    private static ReturnItemRequest ToContract(this ReturnItemInput input) =>
        new()
        {
            ProductId = input.ProductId,
            Quantity = input.Quantity
        };
}

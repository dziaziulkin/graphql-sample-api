using HotChocolate.Data.Filters;
using Sample.Api.GraphQL.Orders;

namespace Sample.Api.GraphQL.Types;

public class OrdersFilterType : FilterInputType<Order>
{
    protected override void Configure(
        IFilterInputTypeDescriptor<Order> descriptor)
    {
        descriptor.Field(f => f.Status).Ignore();
    }
}
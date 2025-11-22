namespace Sample.Api.GraphQL;

public sealed class DaprServiceOptions
{
    public const string ConfigurationSectionName = "Dapr";

    public string OrdersAppId { get; init; } = "orders-service";

    public string UsersAppId { get; init; } = "users-service";

    public string ReturnsAppId { get; init; } = "orders-service";
}

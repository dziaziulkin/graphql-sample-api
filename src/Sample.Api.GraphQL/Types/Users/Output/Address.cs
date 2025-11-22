namespace Sample.Api.GraphQL.Types.Users;

public sealed record class Address(
    string Line1,
    string? Line2,
    string City,
    string StateOrProvince,
    string PostalCode,
    string Country);

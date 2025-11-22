namespace Sample.Services.Users.Contracts.Users;

public sealed record class AddressResponse(string Line1, string? Line2, string City, string StateOrProvince, string PostalCode, string Country);

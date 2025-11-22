using Sample.Api.GraphQL.Types.Users;
using Sample.Services.Users.Contracts.Users;

namespace Sample.Api.GraphQL.Mappings;

internal static class UserMappingExtensions
{
    public static CreateUserRequest ToContractRequest(this CreateUserInput input) =>
        new()
        {
            Email = input.Email,
            FirstName = input.FirstName,
            LastName = input.LastName,
            Address = input.Address.ToContractRequest(),
            Roles = input.Roles
        };

    public static UpdateUserRequest ToContractRequest(this UpdateUserInput input) =>
        new()
        {
            Email = input.Email,
            FirstName = input.FirstName,
            LastName = input.LastName,
            Address = input.Address.ToContractRequest(),
            IsActive = input.IsActive,
            Roles = input.Roles
        };

    public static User ToGraphQLUser(this UserResponse response)
    {
        var address = response.Address?.ToGraphQLAddress();
        return new User(
            response.Id,
            response.Email,
            response.FirstName,
            response.LastName,
            address,
            response.IsActive,
            response.CreatedAt,
            response.Roles?.ToList() ?? []);
    }

    private static Address? ToGraphQLAddress(this AddressResponse response) =>
        new(
            response.Line1,
            response.Line2,
            response.City,
            response.StateOrProvince,
            response.PostalCode,
            response.Country);

    private static AddressRequest? ToContractRequest(this AddressInput? input)
    {
        if (input is null)
        {
            return null;
        }

        return new AddressRequest
        {
            Line1 = input.Line1,
            Line2 = input.Line2,
            City = input.City,
            StateOrProvince = input.StateOrProvince,
            PostalCode = input.PostalCode,
            Country = input.Country
        };
    }
}

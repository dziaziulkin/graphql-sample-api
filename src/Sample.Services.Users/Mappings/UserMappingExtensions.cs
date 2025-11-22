using Sample.Services.Users.Contracts.Users;
using Sample.Services.Users.Domain.Users;
using Sample.Services.Users.Domain.ValueObjects;

namespace Sample.Services.Users.Mappings;

public static class UserMappingExtensions
{
    public static UserResponse ToUserResponse(this User user)
    {
        var address = user.Address is null
            ? null
            : new AddressResponse(
                user.Address.Line1,
                user.Address.Line2,
                user.Address.City,
                user.Address.StateOrProvince,
                user.Address.PostalCode,
                user.Address.Country);

        return new UserResponse(
            user.Id.Value,
            user.Email.Value,
            user.Name.FirstName,
            user.Name.LastName,
            address,
            user.IsActive,
            user.CreatedAt,
            user.Roles);
    }

    public static Address? ToDomainAddress(this AddressRequest? request)
    {
        if (request is null)
        {
            return null;
        }

        return new Address(
            request.Line1,
            request.Line2,
            request.City,
            request.StateOrProvince,
            request.PostalCode,
            request.Country);
    }
}

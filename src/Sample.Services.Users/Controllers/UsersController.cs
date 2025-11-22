using Microsoft.AspNetCore.Mvc;
using Sample.Services.Users.Contracts.Users;
using Sample.Services.Users.Domain.ValueObjects;
using Sample.Services.Users.Mappings;
using Sample.Services.Users.Services;

namespace Sample.Services.Users.Controllers;

[ApiController]
[Route("users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<GetUsersResponse>> GetUsers(
        [FromQuery] GetUsersRequest request,
        CancellationToken cancellationToken)
    {
        var users = await _userService.GetAllAsync(cancellationToken);
        var response = new GetUsersResponse(users.Select(user => user.ToUserResponse()).ToList());

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetUserResponse>> GetUser(
        [FromRoute] GetUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(new UserId(request.Id), cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        return Ok(new GetUserResponse(user.ToUserResponse()));
    }

    [HttpPost]
    public async Task<ActionResult<CreateUserResponse>> CreateUser(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var created = await _userService.CreateAsync(
                new EmailAddress(request.Email),
                new PersonName(request.FirstName, request.LastName),
                request.Address.ToDomainAddress(),
                request.Roles,
                cancellationToken);

            var response = new CreateUserResponse(created.ToUserResponse());
            return CreatedAtAction(nameof(GetUser), new { id = created.Id.Value }, response);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UpdateUserResponse>> UpdateUser(
        [FromRoute] Guid id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        EmailAddress? email = null;

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            try
            {
                email = new EmailAddress(request.Email);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
        }

        PersonName? name = null;
        if (request.FirstName is not null || request.LastName is not null)
        {
            if (request.FirstName is null || request.LastName is null)
            {
                return BadRequest("Both first and last name must be provided together.");
            }

            name = new PersonName(request.FirstName, request.LastName);
        }

        var updated = await _userService.UpdateAsync(
            new UserId(id),
            email,
            name,
            request.Address.ToDomainAddress(),
            request.IsActive,
            request.Roles,
            cancellationToken);

        if (updated is null)
        {
            return NotFound();
        }

        return Ok(new UpdateUserResponse(updated.ToUserResponse()));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeleteUserResponse>> DeleteUser(
        [FromRoute] DeleteUserRequest request,
        CancellationToken cancellationToken)
    {
        var deleted = await _userService.DeleteAsync(new UserId(request.Id), cancellationToken);
        return deleted
            ? Ok(new DeleteUserResponse(true))
            : NotFound(new DeleteUserResponse(false));
    }
}

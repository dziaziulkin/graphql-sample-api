using Microsoft.AspNetCore.Mvc;
using Sample.Services.Orders.Abstractions;
using Sample.Services.Orders.Contracts.Returns;
using Sample.Services.Orders.Domain.ValueObjects;
using Sample.Services.Orders.Mappings;

namespace Sample.Services.Orders.Controllers;

[ApiController]
[Route("users/{userId:guid}/returns")]
public sealed class ReturnsController : ControllerBase
{
    private readonly IReturnService _returnService;
    private readonly IOrderService _orderService;

    public ReturnsController(IReturnService returnService, IOrderService orderService)
    {
        _returnService = returnService;
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<GetReturnsResponse>> GetReturns(
        GetReturnsRequest request,
        CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var userOrders = await _orderService.GetAllAsync(cancellationToken);
        var userOrderIds = userOrders
            .Where(order => order.UserId.Value == request.UserId)
            .Select(order => order.Id)
            .ToHashSet();
        var returns = await _returnService.GetAllAsync(cancellationToken);

        returns = returns.Where(r => userOrderIds.Contains(r.OrderId));

        if (request.OrderId.HasValue)
        {
            var requestedOrder = new OrderId(request.OrderId.Value);

            if (!userOrderIds.Contains(requestedOrder))
            {
                return Ok(new GetReturnsResponse([]));
            }

            returns = returns.Where(r => r.OrderId == requestedOrder);
        }

        var response = new GetReturnsResponse(returns.Select(r => r.ToReturnResponse()).ToList());

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetReturnResponse>> GetReturn(
        GetReturnRequest request,
        CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var result = await _returnService.GetByIdAsync(new ReturnId(request.Id), cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        var order = await _orderService.GetByIdAsync(result.OrderId, cancellationToken);

        if (order is null || order.UserId.Value != request.UserId)
        {
            return NotFound();
        }

        return Ok(new GetReturnResponse(result.ToReturnResponse()));
    }

    [HttpPost]
    public async Task<ActionResult<CreateReturnResponse>> CreateReturn(
        [FromRoute(Name = "userId")]
        Guid userId,
        [FromBody]
        CreateReturnRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            return BadRequest("At least one return item is required.");
        }

        if (userId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        try
        {
            var orderId = new OrderId(request.OrderId);
            var order = await _orderService.GetByIdAsync(orderId, cancellationToken);

            if (order is null || order.UserId.Value != userId)
            {
                return NotFound($"Order '{request.OrderId}' was not found for this user.");
            }

            var created = await _returnService.CreateAsync(
                orderId,
                request.Items.ToDomainItems(),
                request.Reason,
                cancellationToken);
            var response = new CreateReturnResponse(created.ToReturnResponse());

            return CreatedAtAction(nameof(GetReturn), new { userId = userId, id = created.Id.Value }, response);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UpdateReturnResponse>> UpdateReturn(
        [FromRoute(Name = "userId")]
        Guid userId,
        [FromRoute(Name = "id")]
        Guid id,
        [FromBody]
        UpdateReturnRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            return BadRequest("At least one return item is required.");
        }

        if (userId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var returnId = new ReturnId(id);
        var existing = await _returnService.GetByIdAsync(returnId, cancellationToken);
        if (existing is null)
        {
            return NotFound();
        }

        var order = await _orderService.GetByIdAsync(existing.OrderId, cancellationToken);
        if (order is null || order.UserId.Value != userId)
        {
            return NotFound();
        }

        var updated = await _returnService.UpdateAsync(
            returnId,
            request.Status.ToDomainStatus(),
            request.Reason,
            request.Items.ToDomainItems(),
            cancellationToken);

        if (updated is null)
        {
            return NotFound();
        }

        return Ok(new UpdateReturnResponse(updated.ToReturnResponse()));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeleteReturnResponse>> DeleteReturn(
        DeleteReturnRequest request,
        CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var returnId = new ReturnId(request.Id);
        var existing = await _returnService.GetByIdAsync(returnId, cancellationToken);
        if (existing is null)
        {
            return NotFound(new DeleteReturnResponse(false));
        }

        var order = await _orderService.GetByIdAsync(existing.OrderId, cancellationToken);
        if (order is null || order.UserId.Value != request.UserId)
        {
            return NotFound(new DeleteReturnResponse(false));
        }

        var deleted = await _returnService.DeleteAsync(returnId, cancellationToken);
        return deleted
            ? Ok(new DeleteReturnResponse(true))
            : NotFound(new DeleteReturnResponse(false));
    }
}

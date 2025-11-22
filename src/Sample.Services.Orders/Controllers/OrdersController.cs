using Microsoft.AspNetCore.Mvc;
using Sample.Services.Orders.Abstractions;
using Sample.Services.Orders.Contracts.Orders;
using Sample.Services.Orders.Domain.ValueObjects;
using Sample.Services.Orders.Mappings;

namespace Sample.Services.Orders.Controllers;

[ApiController]
[Route("users/{userId:guid}/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<GetOrdersResponse>> GetOrders(
        GetOrdersRequest request,
        CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var orders = await _orderService.GetAllAsync(cancellationToken);

        var filteredOrders = orders
            .Where(order => order.UserId.Value == request.UserId);

        if (request.Status.HasValue)
        {
            filteredOrders = filteredOrders.Where(order => order.Status == request.Status.Value.ToDomainStatus());
        }

        var response = new GetOrdersResponse(filteredOrders.Select(order => order.ToOrderResponse()).ToList());
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetOrderResponse>> GetOrder(
        GetOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var order = await _orderService.GetByIdAsync(request.Id, cancellationToken);

        if (order is null)
        {
            return NotFound();
        }

        if (order.UserId.Value != request.UserId)
        {
            return NotFound();
        }

        return Ok(new GetOrderResponse(order.ToOrderResponse()));
    }

    [HttpPost]
    public async Task<ActionResult<CreateOrderResponse>> CreateOrder(
        [FromRoute] Guid userId,
        [FromBody]
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            return BadRequest("At least one order item is required.");
        }

        if (userId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var created = await _orderService.CreateAsync(
            new UserId(userId),
            request.Items.ToDomainItems(),
            cancellationToken);
        var response = new CreateOrderResponse(created.ToOrderResponse());

        return CreatedAtAction(nameof(GetOrder), new { userId = userId, id = created.Id.Value }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UpdateOrderResponse>> UpdateOrder(
        [FromRoute(Name = "userId")]
        Guid userId,
        [FromRoute(Name = "id")]
        Guid id,
        UpdateOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            return BadRequest("At least one order item is required.");
        }

        if (userId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var existing = await _orderService.GetByIdAsync(new OrderId(id), cancellationToken);
        if (existing is null || existing.UserId.Value != userId)
        {
            return NotFound();
        }

        var updated = await _orderService.UpdateAsync(
            existing.Id,
            request.Status.ToDomainStatus(),
            request.Items.ToDomainItems(),
            cancellationToken);

        if (updated is null)
        {
            return NotFound();
        }

        return Ok(new UpdateOrderResponse(updated.ToOrderResponse()));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeleteOrderResponse>> DeleteOrder(
        DeleteOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            return BadRequest("A user id is required.");
        }

        var existing = await _orderService.GetByIdAsync(new OrderId(request.Id), cancellationToken);

        if (existing is null || existing.UserId.Value != request.UserId)
        {
            return NotFound(new DeleteOrderResponse(false));
        }

        var deleted = await _orderService.DeleteAsync(existing.Id, cancellationToken);

        return deleted
            ? Ok(new DeleteOrderResponse(true))
            : NotFound(new DeleteOrderResponse(false));
    }
}

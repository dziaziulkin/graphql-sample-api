using Sample.Services.Orders.Abstractions;
using Sample.Services.Orders.Domain.Orders;
using Sample.Services.Orders.Domain.Returns;
using Sample.Services.Orders.Domain.ValueObjects;

namespace Sample.Services.Orders.HostedServices;

public sealed class OrdersDataSeederHostedService : IHostedService
{
    private readonly ILogger<OrdersDataSeederHostedService> _logger;
    private readonly IOrderService _orderService;
    private readonly IReturnService _returnService;

    private static readonly UserId AvaCarterId = new(Guid.Parse("9b2bd8d1-3050-4c0e-b55a-2e88be18284d"));
    private static readonly UserId LiamNguyenId = new(Guid.Parse("1fd86ad0-69b4-46e3-9780-83aac06cdd0d"));
    private static readonly UserId MonicaPatelId = new(Guid.Parse("7b86b1c3-0f41-4d23-ae44-d750ce3f4bec"));

    private static readonly OrderSeed[] Seeds =
    [
        new(
            AvaCarterId,
            Items(
                ("SKU-5110", "Noise-Cancelling Headphones", 1, 199.00m),
                ("SKU-2230", "USB-C Docking Station", 1, 129.00m)),
            OrderStatus.Shipped),
        new(
            AvaCarterId,
            Items(("SKU-1200", "27\" 4K Monitor", 1, 329.00m)),
            OrderStatus.Completed),
        new(
            AvaCarterId,
            Items(
                ("SKU-2400", "Mechanical Keyboard", 1, 149.00m),
                ("SKU-2410", "Precision Mouse", 1, 89.00m)),
            OrderStatus.Paid),
        new(
            AvaCarterId,
            Items(("SKU-8001", "Ergonomic Chair", 1, 429.00m)),
            OrderStatus.Pending),
        new(
            AvaCarterId,
            Items(("SKU-3300", "Portable SSD 1TB", 1, 119.00m)),
            OrderStatus.Completed),
        new(
            AvaCarterId,
            Items(
                ("SKU-9100", "4K Webcam", 1, 149.00m),
                ("SKU-9101", "LED Ring Light", 1, 59.00m)),
            OrderStatus.Shipped),
        new(
            AvaCarterId,
            Items(
                ("SKU-6010", "Laptop Stand", 1, 79.00m),
                ("SKU-6020", "HDMI Cable Pack", 2, 15.00m)),
            OrderStatus.Completed),
        new(
            AvaCarterId,
            Items(
                ("SKU-7000", "Desk Mat", 1, 39.00m),
                ("SKU-7010", "Cable Organizer", 1, 19.00m)),
            OrderStatus.Completed),
        new(
            AvaCarterId,
            Items(("SKU-7750", "Wi-Fi Mesh Node", 2, 99.00m)),
            OrderStatus.Shipped),
        new(
            AvaCarterId,
            Items(("SKU-9900", "Noise-Isolating Earbuds", 1, 89.00m)),
            OrderStatus.Cancelled),
        new(
            LiamNguyenId,
            Items(
                ("SKU-9001", "Trail Running Shoes", 1, 139.99m),
                ("SKU-4770", "Hydration Pack", 1, 89.50m)),
            OrderStatus.Completed),
        new(
            LiamNguyenId,
            Items(("SKU-7011", "Merino Running Socks", 3, 18.00m)),
            OrderStatus.Paid),
        new(
            LiamNguyenId,
            Items(("SKU-7200", "GPS Running Watch", 1, 299.00m)),
            OrderStatus.Shipped),
        new(
            LiamNguyenId,
            Items(("SKU-7550", "Energy Gel Variety Pack", 1, 36.00m)),
            OrderStatus.Pending),
        new(
            LiamNguyenId,
            Items(("SKU-8100", "Ultralight Backpacking Tent", 1, 429.00m)),
            OrderStatus.Completed),
        new(
            LiamNguyenId,
            Items(("SKU-8200", "Insulated Sleeping Pad", 1, 169.00m)),
            OrderStatus.Completed),
        new(
            LiamNguyenId,
            Items(
                ("SKU-8450", "Compact Camp Stove", 1, 74.00m),
                ("SKU-8451", "Fuel Canister", 2, 9.00m)),
            OrderStatus.Shipped),
        new(
            LiamNguyenId,
            Items(("SKU-8600", "Packable Down Jacket", 1, 199.00m)),
            OrderStatus.Completed),
        new(
            LiamNguyenId,
            Items(("SKU-8800", "Carbon Trekking Poles", 1, 149.00m)),
            OrderStatus.Paid),
        new(
            LiamNguyenId,
            Items(("SKU-9950", "Waterproof Trail Gloves", 1, 59.00m)),
            OrderStatus.Cancelled),
        new(
            MonicaPatelId,
            Items(("SKU-3100", "Standing Desk Converter", 1, 249.00m)),
            OrderStatus.Cancelled),
        new(
            MonicaPatelId,
            Items(("SKU-3050", "Dual Monitor Arm", 1, 189.00m)),
            OrderStatus.Completed),
        new(
            MonicaPatelId,
            Items(("SKU-3105", "Active Sitting Stool", 1, 259.00m)),
            OrderStatus.Paid),
        new(
            MonicaPatelId,
            Items(("SKU-3150", "Ergonomic Foot Rest", 1, 49.00m)),
            OrderStatus.Pending),
        new(
            MonicaPatelId,
            Items(("SKU-3200", "Acoustic Desk Panels", 2, 129.00m)),
            OrderStatus.Shipped),
        new(
            MonicaPatelId,
            Items(("SKU-3250", "Video Conference Light", 1, 89.00m)),
            OrderStatus.Shipped),
        new(
            MonicaPatelId,
            Items(("SKU-3305", "Glass Whiteboard", 1, 219.00m)),
            OrderStatus.Completed),
        new(
            MonicaPatelId,
            Items(("SKU-3400", "Fine Tip Marker Set", 2, 24.00m)),
            OrderStatus.Completed),
        new(
            MonicaPatelId,
            Items(("SKU-3450", "Travel Laptop Backpack", 1, 129.00m)),
            OrderStatus.Shipped),
        new(
            MonicaPatelId,
            Items(("SKU-3500", "USB-C Hub Pro", 1, 99.00m)),
            OrderStatus.Paid)
    ];

    public OrdersDataSeederHostedService(
        ILogger<OrdersDataSeederHostedService> logger,
        IOrderService orderService,
        IReturnService returnService)
    {
        _logger = logger;
        _orderService = orderService;
        _returnService = returnService;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var existing = await _orderService.GetAllAsync(cancellationToken);

        if (existing.Count > 0)
        {
            _logger.LogInformation("Orders store already contains {OrderCount} orders. Skipping seeding.", existing.Count);
            return;
        }

        var seededOrders = await SeedOrdersAsync(cancellationToken);
        var seededReturns = await SeedReturnsAsync(seededOrders, cancellationToken);

        _logger.LogInformation(
            "Seeded {OrderCount} orders and {ReturnCount} return requests for quick testing.",
            seededOrders.Count,
            seededReturns);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task<IReadOnlyList<Order>> SeedOrdersAsync(CancellationToken cancellationToken)
    {
        var createdOrders = new List<Order>(Seeds.Length);

        foreach (var seed in Seeds)
        {
            var created = await _orderService.CreateAsync(seed.UserId, seed.Items(), cancellationToken);

            if (seed.Status != created.Status)
            {
                created = await _orderService.UpdateAsync(created.Id, seed.Status, created.Items, cancellationToken) ?? created;
            }

            createdOrders.Add(created);
        }

        return createdOrders;
    }

    private async Task<int> SeedReturnsAsync(IReadOnlyList<Order> orders, CancellationToken cancellationToken)
    {
        if (orders.Count == 0)
        {
            return 0;
        }

        var reasons = new[]
        {
            "Item arrived damaged in transit.",
            "Needed a different size or fit.",
            "Quality did not meet expectations.",
            "Ordered by mistake.",
            "Switched to another product."
        };

        var createdReturns = 0;

        foreach (var userOrders in orders.GroupBy(order => order.UserId))
        {
            var ordersForReturns = userOrders.Take(5).ToList();

            foreach (var (order, reason) in ordersForReturns.Zip(reasons, (order, reason) => (order, reason)))
            {
                var items = new[]
                {
                    ReturnItem.Create(order.Items.First().ProductId, 1)
                };

                await _returnService.CreateAsync(order.Id, items, reason, cancellationToken);
                createdReturns++;
            }
        }

        return createdReturns;
    }

    private static Func<IReadOnlyCollection<OrderItem>> Items(params (string Sku, string Name, int Quantity, decimal UnitPrice)[] items) =>
        () => items.Select(item => OrderItem.Create(new ProductId(item.Sku), item.Name, item.Quantity, item.UnitPrice)).ToArray();

    private sealed record OrderSeed(UserId UserId, Func<IReadOnlyCollection<OrderItem>> Items, OrderStatus Status);
}

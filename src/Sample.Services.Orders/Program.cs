using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Sample.Services.Orders.Abstractions;
using Sample.Services.Orders.ExceptionHandlers;
using Sample.Services.Orders.HostedServices;
using Sample.Services.Orders.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddOpenTelemetry(
    b =>
    {
        b.IncludeFormattedMessage = true;
        b.IncludeScopes = true;
        b.ParseStateValues = true;
        b.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Sample.Services.Orders"));
    });

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<IOrderService, OrderService>();
builder.Services.AddSingleton<IReturnService, ReturnService>();
builder.Services.AddHostedService<OrdersDataSeederHostedService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddOpenTelemetry()
    .WithTracing(
        b =>
        {
            b.AddHttpClientInstrumentation();
            b.AddAspNetCoreInstrumentation();
            b.AddConsoleExporter();
        });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseExceptionHandler();
app.MapControllers();

app.Run();

using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Sample.Api.GraphQL;
using Sample.Api.GraphQL.Clients.Orders;
using Sample.Api.GraphQL.Clients.Returns;
using Sample.Api.GraphQL.Clients.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddOpenTelemetry(
    b =>
    {
        b.IncludeFormattedMessage = true;
        b.IncludeScopes = true;
        b.ParseStateValues = true;
        b.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Sample.Api.GraphQL"));
    });

var services = builder.Services;

services.Configure<DaprServiceOptions>(builder.Configuration.GetSection(DaprServiceOptions.ConfigurationSectionName));
services.AddScoped<IOrdersServiceClient, OrdersServiceClient>();
services.AddScoped<IReturnsServiceClient, ReturnsServiceClient>();
services.AddScoped<IUsersServiceClient, UsersServiceClient>();
services.AddOpenTelemetry()
    .WithTracing(
      b =>
      {
          b.AddHttpClientInstrumentation();
          b.AddAspNetCoreInstrumentation();
          b.AddHotChocolateInstrumentation();
          b.AddConsoleExporter();
      });

builder.AddGraphQL()
    .AddTypes()
    .ModifyPagingOptions(options =>
    {
        options.DefaultPageSize = 5;
        options.MaxPageSize = 10;
        options.IncludeTotalCount = true;
    })
    .AddFiltering()
    .AddSorting()
    .AddInstrumentation();

var app = builder.Build();

app.MapGraphQL();

app.RunWithGraphQLCommands(args);

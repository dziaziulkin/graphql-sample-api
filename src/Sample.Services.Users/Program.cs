using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Sample.Services.Users.ExceptionHandlers;
using Sample.Services.Users.HostedServices;
using Sample.Services.Users.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddOpenTelemetry(
    b =>
    {
        b.IncludeFormattedMessage = true;
        b.IncludeScopes = true;
        b.ParseStateValues = true;
        b.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Sample.Services.Users"));
    });

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddHostedService<UsersDataSeederHostedService>();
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

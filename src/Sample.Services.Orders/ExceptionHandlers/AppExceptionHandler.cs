using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Sample.Services.Orders.ExceptionHandlers;

public sealed class AppExceptionHandler : IExceptionHandler
{
    private readonly ILogger<AppExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public AppExceptionHandler(ILogger<AppExceptionHandler> logger,
        IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {

        var context = new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception
        };

        _logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);
        context.ProblemDetails = BuildProblemDetails(exception);
        context.HttpContext.Response.StatusCode = context.ProblemDetails.Status ?? StatusCodes.Status500InternalServerError;

        try
        {
            await _problemDetailsService.WriteAsync(context);
        }
        catch (Exception writerException)
        {
            _logger.LogError(writerException, "Unable to write problem details to response: {Message}", writerException.Message);
        }

        return true;
    }

    private ProblemDetails BuildProblemDetails(Exception unhandledException)
    {
        var problemDetails = new ProblemDetails()
        {
            Status = StatusCodes.Status500InternalServerError,
            Type = "InternalServerError",
            Title = "Internal Server Error",
        };

        problemDetails.Detail = unhandledException.InnerException is not null
            ? unhandledException.GetBaseException().Message
            : unhandledException.Message;

        return problemDetails;
    }
}

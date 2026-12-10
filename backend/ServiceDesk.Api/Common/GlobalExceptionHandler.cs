using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ServiceDesk.Api.Common;

/// <summary>
/// Last-resort handler for exceptions that escape controllers and services.
/// Logs each exception once and returns an RFC 7807 problem+json response.
/// Expected failures (validation, not found, conflicts) should still go through <see cref="Result{T}"/>,
/// not exceptions.
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService,
    IHostEnvironment environment) : IExceptionHandler
{
    /// <summary>Non-standard (nginx) status for "client closed the request".</summary>
    private const int ClientClosedRequest = 499;

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var request = httpContext.Request;

        // The client went away (e.g. navigated off, timed out). Not a server fault, and nobody is listening.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("Request {Method} {Path} was cancelled by the client", request.Method, request.Path);
            httpContext.Response.StatusCode = ClientClosedRequest;
            return true;
        }

        var (statusCode, title) = exception switch
        {
            BadHttpRequestException bad => (bad.StatusCode, "Bad request"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", request.Method, request.Path);
        }
        else
        {
            logger.LogWarning("Bad request for {Method} {Path}: {Reason}", request.Method, request.Path, exception.Message);
        }

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                // Exception messages can leak internals (SQL, file paths), so only show them in Development.
                Detail = environment.IsDevelopment() ? exception.Message : null,
                Instance = $"{request.Method} {request.Path}"
            }
        });
    }
}

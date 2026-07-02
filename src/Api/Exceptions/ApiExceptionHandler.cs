using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CloudFin.VendorService.Api.Exceptions;

public sealed class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var response = MapException(exception);

        LogException(exception, response);

        httpContext.Response.StatusCode = response.StatusCode;
        httpContext.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = response.StatusCode,
            Title = response.Title,
            Detail = response.Detail,
            Instance = httpContext.Request.Path
        };

        problem.Extensions["code"] = response.ErrorCode;
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            cancellationToken: cancellationToken);

        return true;
    }

    private void LogException(
        Exception exception,
        ErrorResponse response)
    {
        if (response.StatusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Request failed with error code {ErrorCode}.",
                response.ErrorCode);

            return;
        }

        _logger.LogWarning(
            exception,
            "Request failed with error code {ErrorCode}.",
            response.ErrorCode);
    }

    private static ErrorResponse MapException(Exception exception)
    {
        if (exception is VendorApiException vendorException)
        {
            return new ErrorResponse(
                vendorException.StatusCode,
                GetTitle(vendorException.StatusCode),
                vendorException.Message,
                vendorException.ErrorCode);
        }

        return new ErrorResponse(
            StatusCodes.Status500InternalServerError,
            "Unexpected server error",
            "An unexpected error occurred.",
            "unexpected_error");
    }

    private static string GetTitle(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest => "Invalid vendor request",
            StatusCodes.Status404NotFound => "Vendor not found",
            StatusCodes.Status409Conflict => "Vendor conflict",
            StatusCodes.Status503ServiceUnavailable =>
                "Vendor data source unavailable",
            _ => "Vendor operation failed"
        };
    }

    private sealed record ErrorResponse(
        int StatusCode,
        string Title,
        string Detail,
        string ErrorCode);
}

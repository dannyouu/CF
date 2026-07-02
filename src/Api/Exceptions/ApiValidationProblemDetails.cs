using Microsoft.AspNetCore.Mvc;

namespace CloudFin.VendorService.Api.Exceptions;

public static class ApiValidationProblemDetails
{
    public static IActionResult CreateResponse(ActionContext context)
    {
        var problem = new ValidationProblemDetails(context.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
            Instance = context.HttpContext.Request.Path
        };

        problem.Extensions["code"] = "validation_failed";
        problem.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;

        return new BadRequestObjectResult(problem)
        {
            ContentTypes = { "application/problem+json" }
        };
    }
}

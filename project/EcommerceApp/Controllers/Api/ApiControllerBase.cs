using EcommerceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers.Api;

public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult ToFailure<T>(ServiceOperationResult<T> result)
    {
        return result.Failure switch
        {
            ServiceFailureKind.NotFound => CreateProblem(
                StatusCodes.Status404NotFound,
                "Not Found",
                "The requested resource was not found."),
            ServiceFailureKind.Conflict => CreateProblem(
                StatusCodes.Status409Conflict,
                "Conflict",
                string.Join(" ", result.Errors.Select(error => error.Message))),
            ServiceFailureKind.Validation => CreateValidationProblem(
                result.Errors
                    .GroupBy(error => error.Field)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.Message).ToArray())),
            _ => CreateProblem(
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred.")
        };
    }

    protected ObjectResult CreateProblem(int status, string title, string detail)
    {
        return new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path
        })
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }

    protected ActionResult CreateValidationProblem(
        string field,
        string message)
    {
        return CreateValidationProblem(new Dictionary<string, string[]>
        {
            [field] = new[] { message }
        });
    }

    private ActionResult CreateValidationProblem(
        IDictionary<string, string[]> errors)
    {
        return new ObjectResult(new ValidationProblemDetails(errors)
        {
            Title = "One or more validation errors occurred.",
            Status = StatusCodes.Status400BadRequest,
            Instance = HttpContext.Request.Path
        })
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentTypes = { "application/problem+json" }
        };
    }
}

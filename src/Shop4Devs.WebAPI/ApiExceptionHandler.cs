using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Shop4Devs.Domain;

namespace Shop4Devs.WebAPI;

/// <summary>Turns the failures that the client can fix into an answer. Anything else stays a plain 500.</summary>
internal sealed class ApiExceptionHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            ValidationException validation => new ValidationProblemDetails(Group(validation))
            {
                Status = StatusCodes.Status400BadRequest,
            },
            ConflictException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Detail = exception.Message,
            },
            _ => null,
        };
        if (problem is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        await problems.WriteAsync(new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = problem });
        return true;
    }

    private static Dictionary<string, string[]> Group(ValidationException exception) =>
        exception.Errors
            .GroupBy(error => error.PropertyName, error => error.ErrorMessage)
            .ToDictionary(errors => errors.Key, errors => errors.ToArray());
}

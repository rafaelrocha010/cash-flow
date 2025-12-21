using System.Net;
using System.Text.Json;
using CashFlow.Transactions.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Transactions.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (FluentValidation.ValidationException ex) // ✅ força FluentValidation
        {
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.BadRequest,
                title: "Validation error",
                detail: "One or more validation errors occurred.",
                errors: ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }
        catch (DomainException ex)
        {
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.UnprocessableEntity,
                title: "Domain error",
                detail: ex.Message);
        }
        catch (Exception ex)
        {
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.InternalServerError,
                title: "Unexpected error",
                detail: "An unexpected error occurred.",
                trace: ex.Message);
        }
    }

    private static async Task WriteProblemDetailsAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string title,
        string detail,
        object? errors = null,
        string? trace = null)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var problem = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        var payload = new
        {
            problem.Status,
            problem.Title,
            problem.Detail,
            problem.Instance,
            Errors = errors,
            Trace = trace
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }
}

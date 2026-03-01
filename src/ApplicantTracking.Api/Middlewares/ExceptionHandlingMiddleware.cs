using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ApplicantTracking.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception");

            await HandleExceptionAsync(context, exception);
        }
    }

    private static Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var problemDetails = exception switch
        {
            ListCandidateNotFoundException ex => new ProblemDetails
            {
                Title = "Not Found",
                Detail = ex.Message,
                Status = (int)HttpStatusCode.NotFound
            },

            CandidateNotFoundException ex => new ProblemDetails
            {
                Title = "Not Found",
                Detail = ex.Message,
                Status = (int)HttpStatusCode.NotFound
            },

            CandidateAlreadyExistsException ex => new ProblemDetails
            {
                Title = "Conflict",
                Detail = ex.Message,
                Status = (int)HttpStatusCode.Conflict
            },

            _ => new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An unexpected error occurred.",
                Status = (int)HttpStatusCode.InternalServerError
            }
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = problemDetails.Status!.Value;

        var json = JsonSerializer.Serialize(problemDetails);

        return context.Response.WriteAsync(json);
    }
}

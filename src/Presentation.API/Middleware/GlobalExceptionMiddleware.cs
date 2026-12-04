
using Core.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Presentation.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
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
            _logger.LogError(
                exception,
                "Error procesando la solicitud HTTP.");

            var (statusCode, title, detail) = exception switch
            {
                KeyNotFoundException =>
                    (404, "Recurso no encontrado", exception.Message),

                NotFoundException =>
                    (404, "Recurso no encontrado", exception.Message),

                BusinessRuleException =>
                    (400, "Regla de negocio incumplida", exception.Message),

                InvalidOperationException =>
                    (400, "Operación no permitida", exception.Message),

                _ =>
                    (500, "Error interno del servidor",
                    "Ocurrió un error inesperado.")
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] =
                context.TraceIdentifier;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(problem)
            );
        }
    }
}

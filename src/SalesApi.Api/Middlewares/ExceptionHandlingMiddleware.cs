using System.Net;
using System.Text.Json;
using SalesApi.Application.Exceptions;
using SalesApi.Domain.Exceptions;

namespace SalesApi.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex) { await HandleAsync(context, ex); }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var (status, message) = ex switch
        {
            DomainException de => ((int)HttpStatusCode.BadRequest, de.Message),
            NotFoundException ne => ((int)HttpStatusCode.NotFound, ne.Message),
            ConflictException ce => ((int)HttpStatusCode.Conflict, ce.Message),
            ForbiddenException fe => ((int)HttpStatusCode.Forbidden, fe.Message),
            ApplicationLayerException ae => ((int)HttpStatusCode.BadRequest, ae.Message),
            _ => ((int)HttpStatusCode.InternalServerError, "Erro interno do servidor.")
        };

        if (status >= 500) _logger.LogError(ex, "Erro não tratado");
        else _logger.LogWarning(ex, "Falha de requisição");

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = message }));
    }
}

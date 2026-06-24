using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using OrderManagement.Domain.Exceptions;
using System;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace OrderManagement.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception has occurred while executing the request.");
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var statusCode = exception switch
        {
            ValidationException => HttpStatusCode.BadRequest,
            UnauthorizedException => HttpStatusCode.Unauthorized,
            CustomerNotFoundException => HttpStatusCode.NotFound,
            ProductNotFoundException => HttpStatusCode.NotFound,
            OrderNotFoundException => HttpStatusCode.NotFound,
            InsufficientStockException => HttpStatusCode.BadRequest,
            InvalidOperationException => HttpStatusCode.BadRequest,
            ArgumentException => HttpStatusCode.BadRequest,
            _ => HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = (int)statusCode;

        object responsePayload;

        if (exception is ValidationException valEx)
        {
            responsePayload = new
            {
                Status = context.Response.StatusCode,
                Title = "Validation Error",
                Errors = valEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }).ToList()
            };
        }
        else
        {
            responsePayload = new
            {
                Status = context.Response.StatusCode,
                Title = statusCode.ToString(),
                Detail = exception.Message
            };
        }

        var json = JsonSerializer.Serialize(responsePayload);
        return context.Response.WriteAsync(json);
    }
}

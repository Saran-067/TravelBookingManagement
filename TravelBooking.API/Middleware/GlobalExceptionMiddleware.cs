using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TravelBooking.Core.Exceptions;

using CustomUnauthorizedAccessException =
    TravelBooking.Core.Exceptions.UnauthorizedAccessException;

namespace TravelBooking.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    private readonly ILogger<GlobalExceptionMiddleware>
        _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(
                context,
                exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var statusCode =
            GetStatusCode(exception);

        LogException(
            exception,
            statusCode,
            context);

        if (context.Response.HasStarted)
        {
            throw exception;
        }

        context.Response.Clear();

        context.Response.StatusCode =
            statusCode;

        context.Response.ContentType =
            "application/problem+json";

        var response = new
        {
            type = GetErrorType(statusCode),

            title = GetTitle(statusCode),

            status = statusCode,

            detail = GetSafeMessage(
                exception,
                statusCode),

            instance =
                context.Request.Path.Value,

            traceId =
                context.TraceIdentifier
        };

        var jsonOptions =
            new JsonSerializerOptions
            {
                PropertyNamingPolicy =
                    JsonNamingPolicy.CamelCase
            };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(
                response,
                jsonOptions));
    }

    private static int GetStatusCode(
        Exception exception)
    {
        return exception switch
        {
            DataValidationException =>
                StatusCodes.Status400BadRequest,

            DuplicateEmailException =>
                StatusCodes.Status409Conflict,

            InvalidCredentialsException =>
                StatusCodes.Status401Unauthorized,

            ResultNotFoundException =>
                StatusCodes.Status404NotFound,

            CustomUnauthorizedAccessException =>
                StatusCodes.Status403Forbidden,

            System.UnauthorizedAccessException =>
                StatusCodes.Status403Forbidden,

            ArgumentException =>
                StatusCodes.Status400BadRequest,

            KeyNotFoundException =>
                StatusCodes.Status404NotFound,

            InvalidOperationException =>
                StatusCodes.Status409Conflict,

            DbUpdateConcurrencyException =>
                StatusCodes.Status409Conflict,

            DbUpdateException =>
                StatusCodes.Status409Conflict,

            _ =>
                StatusCodes.Status500InternalServerError
        };
    }

    private static string GetTitle(
        int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest =>
                "Bad Request",

            StatusCodes.Status401Unauthorized =>
                "Unauthorized",

            StatusCodes.Status403Forbidden =>
                "Forbidden",

            StatusCodes.Status404NotFound =>
                "Resource Not Found",

            StatusCodes.Status409Conflict =>
                "Conflict",

            _ =>
                "Internal Server Error"
        };
    }

    private static string GetErrorType(
        int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest =>
                "https://httpstatuses.com/400",

            StatusCodes.Status401Unauthorized =>
                "https://httpstatuses.com/401",

            StatusCodes.Status403Forbidden =>
                "https://httpstatuses.com/403",

            StatusCodes.Status404NotFound =>
                "https://httpstatuses.com/404",

            StatusCodes.Status409Conflict =>
                "https://httpstatuses.com/409",

            _ =>
                "https://httpstatuses.com/500"
        };
    }

    private static string GetSafeMessage(
        Exception exception,
        int statusCode)
    {
        if (statusCode ==
            StatusCodes.Status500InternalServerError)
        {
            return
                "An unexpected error occurred. " +
                "Please try again later.";
        }

        if (exception is DbUpdateConcurrencyException)
        {
            return
                "The record was modified by another " +
                "request. Please refresh and try again.";
        }

        if (exception is DbUpdateException)
        {
            return GetDatabaseErrorMessage(
                exception);
        }

        return string.IsNullOrWhiteSpace(
                exception.Message)
            ? GetTitle(statusCode)
            : exception.Message;
    }

    private static string GetDatabaseErrorMessage(
        Exception exception)
    {
        var innerMessage =
            exception.InnerException?.Message ??
            exception.Message;

        if (innerMessage.Contains(
                "UNIQUE",
                StringComparison.OrdinalIgnoreCase) ||
            innerMessage.Contains(
                "duplicate",
                StringComparison.OrdinalIgnoreCase))
        {
            return
                "A record with the same unique value " +
                "already exists.";
        }

        if (innerMessage.Contains(
                "FOREIGN KEY",
                StringComparison.OrdinalIgnoreCase) ||
            innerMessage.Contains(
                "REFERENCE constraint",
                StringComparison.OrdinalIgnoreCase))
        {
            return
                "The operation cannot be completed " +
                "because the record is referenced by " +
                "another resource.";
        }

        if (innerMessage.Contains(
                "would be truncated",
                StringComparison.OrdinalIgnoreCase))
        {
            return
                "One or more values exceed the maximum " +
                "allowed length.";
        }

        return
            "A database conflict occurred while " +
            "processing the request.";
    }

    private void LogException(
        Exception exception,
        int statusCode,
        HttpContext context)
    {
        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception for {Method} " +
                "{Path}. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);

            return;
        }

        _logger.LogWarning(
            exception,
            "Request failed with status {StatusCode} " +
            "for {Method} {Path}. TraceId: {TraceId}",
            statusCode,
            context.Request.Method,
            context.Request.Path,
            context.TraceIdentifier);
    }
}
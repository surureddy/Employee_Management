using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Core.Exceptions;
using System.Net;
using System.Text.Json;

namespace EmployeeManagement.WebApi.Middlewares;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class ExceptionHandlingMiddleware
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
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An error occurred: {Message}", exception.Message);

        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            NotFoundException notFoundEx => new
            {
                statusCode = (int)HttpStatusCode.NotFound,
                response = ApiResponse<object>.ErrorResponse("NOT_FOUND", notFoundEx.Message)
            },
            ValidationException validationEx => new
            {
                statusCode = (int)HttpStatusCode.BadRequest,
                response = new ApiResponse<object>
                {
                    Success = false,
                    Error = new ErrorDetails
                    {
                        Code = "VALIDATION_ERROR",
                        Message = validationEx.Message,
                        ValidationErrors = validationEx.Errors
                    }
                }
            },
            UnauthorizedException unauthorizedEx => new
            {
                statusCode = (int)HttpStatusCode.Unauthorized,
                response = ApiResponse<object>.ErrorResponse("UNAUTHORIZED", unauthorizedEx.Message)
            },
            ForbiddenException forbiddenEx => new
            {
                statusCode = (int)HttpStatusCode.Forbidden,
                response = ApiResponse<object>.ErrorResponse("FORBIDDEN", forbiddenEx.Message)
            },
            _ => new
            {
                statusCode = (int)HttpStatusCode.InternalServerError,
                response = ApiResponse<object>.ErrorResponse("INTERNAL_ERROR", "An unexpected error occurred. Please try again later.")
            }
        };

        context.Response.StatusCode = response.statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(response.response));
    }
}


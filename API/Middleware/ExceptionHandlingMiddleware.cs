using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Application.Exceptions;

namespace API.Middleware
{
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
            // Log full exception details internally only
            _logger.LogError(exception, "An exception occurred during request processing.");

            var response = context.Response;
            response.ContentType = "application/json";
            var traceId = context.TraceIdentifier;

            var (statusCode, message) = exception switch
            {
                NotFoundException e => ((int)HttpStatusCode.NotFound, e.Message),
                ValidationException e => ((int)HttpStatusCode.BadRequest, e.Message),
                ConflictException e => ((int)HttpStatusCode.Conflict, e.Message),
                ForbiddenAccessException e => ((int)HttpStatusCode.Forbidden, e.Message),
                UnauthorizedAccessException e => ((int)HttpStatusCode.Unauthorized, e.Message),
                // Handle FluentValidation Exception dynamically by checking type name explicitly
                _ when exception.GetType().Name == "ValidationException" => ((int)HttpStatusCode.BadRequest, exception.Message),
                _ => ((int)HttpStatusCode.InternalServerError, exception.InnerException?.Message ?? exception.Message)
            };

            response.StatusCode = statusCode;

            var errorResponse = new
            {
                statusCode = statusCode,
                message = message,
                traceId = traceId
            };

            // Use camelCase serialization policy to match standard frontend expectations if not strictly using the anonymous object casing
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var result = JsonSerializer.Serialize(errorResponse, options);

            await response.WriteAsync(result);
        }
    }
}

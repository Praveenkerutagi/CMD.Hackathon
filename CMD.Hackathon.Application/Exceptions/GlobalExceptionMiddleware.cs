using CMD.Hackathon.Application.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.Exceptions
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = context.TraceIdentifier; // or from header
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, correlationId);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex, string correlationId)
        {
            // Default
            var statusCode = HttpStatusCode.InternalServerError;
            var type = "Error";
            var priority = "High";
            var message = "An unexpected error occurred.";

            // Map known exceptions to specific codes & messages
            switch (ex)
            {
                case InvalidAppointmentDateException _:
                    statusCode = HttpStatusCode.BadRequest;
                    type = "Validation";
                    priority = "Medium";
                    message = ex.Message;
                    break;
                case DoctorUnavailableException _:
                    statusCode = HttpStatusCode.Conflict;
                    type = "Conflict";
                    priority = "High";
                    message = ex.Message;
                    break;
                case ArgumentException _:
                    statusCode = HttpStatusCode.BadRequest;
                    type = "Validation";
                    priority = "Medium";
                    message = ex.Message;
                    break;
                default:
                    // keep defaults
                    break;
            }

            // Log structured data
            _logger.Log(
                LogLevel.Error,
                ex,
                "Unhandled exception. Type:{Type}, Priority:{Priority}, CorrelationId:{CorrelationId}, ExceptionMessage:{Message}",
                type, priority, correlationId, ex.Message
            );

            var errorResponse = new ErrorResponse
            {
                Message = message,
                Type = type,
                Priority = priority,
                DateTime = DateTime.UtcNow,
                CorrelationId = correlationId
            };

            var payload = JsonSerializer.Serialize(errorResponse);

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)statusCode;
            await context.Response.WriteAsync(payload);
        }
    }
}

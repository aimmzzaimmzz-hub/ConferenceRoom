using Microsoft.AspNetCore.Http;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProjectAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleException(context, ex);
            }
        }

        private async Task HandleException(HttpContext context, Exception exception)
        {
            var statusCode = exception switch
            {
                InvalidOperationException ex when ex.Message?.IndexOf("not found", StringComparison.OrdinalIgnoreCase) >= 0
                    => StatusCodes.Status404NotFound,

                InvalidOperationException
                    => StatusCodes.Status400BadRequest,

                ArgumentException
                    => StatusCodes.Status400BadRequest,

                _ => StatusCodes.Status500InternalServerError
            };

            context.Response.ContentType = "text/plain";
            context.Response.StatusCode = statusCode;

            var response = statusCode == 500
                ? "An unexpected error occurred."
                : exception.Message;

            await context.Response.WriteAsync(response ?? string.Empty);
        }
    }
}

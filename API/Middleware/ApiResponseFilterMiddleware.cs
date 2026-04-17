using Shared.ApiClient.Base;
using Shared.Exceptions;

namespace API.Middleware
{
    public class ApiResponseMiddleware
    {
        private readonly RequestDelegate next;

        public ApiResponseMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now}] ERROR: {ex}");
                await HandleException(context, ex);
            }
        }

        private static async Task HandleException(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            int statusCode;
            string message;
            List<string> errors = new();

            switch (ex)
            {
                case NotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    message = ex.Message;
                    break;

                case Shared.Exceptions.ValidationException validationEx:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = validationEx.Message;
                    errors = validationEx.Errors;
                    break;

                case FluentValidation.ValidationException fluentEx:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = "Errores de validación";
                    errors = fluentEx.Errors
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    break;

                case UnauthorizedAccessException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    message = "No autorizado";
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    message = "Error interno del servidor";
                    break;
            }

            context.Response.StatusCode = statusCode;

            var response = ApiResponse<string>.Fail(message, errors, context.TraceIdentifier);           

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
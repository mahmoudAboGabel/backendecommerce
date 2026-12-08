namespace CommerceShop.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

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
                // Continue executing the request
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An unexpected error occurred");

                // Handle the exception
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType = "application/json";

            var statusCode = exception switch
            {
                DuplicateEmailException =>
                    StatusCodes.Status409Conflict,

                NotFoundException =>
                    StatusCodes.Status404NotFound,

                ArgumentException =>
                    StatusCodes.Status400BadRequest,

                UnauthorizedAccessException
                    => StatusCodes.Status401Unauthorized,

                _ =>
                    StatusCodes.Status500InternalServerError
            };

            var message = statusCode == 500
                ? "An unexpected error occurred"
                : exception.Message;

            context.Response.StatusCode = statusCode;

            var response = new
            {
                statusCode = statusCode,
                message = message,
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}

using StudentManagementSystemZest.DTOs;
using System.Net;

namespace StudentManagementSystemZest.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        
        // ILogger allows us to write errors to the console 
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// This method intercepts every single request coming into the API.
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                // Let the request pass through to the Controller
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                // If the Controller, Service, or Database crashes, the error " and gets caught right here
                
                _logger.LogError($"Something went wrong: {ex}");
                
                //  Send a clean, simple error back to the user
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Tell the browser/client we are sending back JSON data
            context.Response.ContentType = "application/json";
            
            // Default to a 500 Internal Server Error (meaning our code broke)
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // Optional: We can map specific exceptions to specific HTTP status codes.
            // For example, if our Service throws a KeyNotFoundException, we change the status to 404 Not Found.
            if (exception is KeyNotFoundException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            }

            // Create our standard error model and write it to the response
            var response = new ErrorDetails()
            {
                StatusCode = context.Response.StatusCode,
                Message = exception.Message
            };

            return context.Response.WriteAsync(response.ToString());
        }
    }
}

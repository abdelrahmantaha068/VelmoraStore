namespace Velmora.Middelwares
{
    public class RequestLoggingMiddelware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddelware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task InvokeAsync(HttpContext context)
        {
            // Log the request details
            Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
            // Call the next middleware in the pipeline
            await _next(context);

            Console.WriteLine($"Response: {context.Response.StatusCode}");
        }
    }
}

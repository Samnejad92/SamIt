using SamIt.Services.Interfaces;

namespace SamIt.Middlewares
{
    public class VisitorTrackingMiddleware
    {
        private readonly RequestDelegate _next;

        public VisitorTrackingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            IVisitorService visitorService)
        {
            await visitorService.LogAsync(context);

            await _next(context);
        }
    }
}

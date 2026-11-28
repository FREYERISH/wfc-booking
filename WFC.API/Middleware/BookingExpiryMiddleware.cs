using WFC.API.Data;
using WFC.API.Utilities;
using Microsoft.EntityFrameworkCore;

namespace WFC.API.Middleware
{
    public class BookingExpiryMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<BookingExpiryMiddleware> _logger;

        public BookingExpiryMiddleware(RequestDelegate next, ILogger<BookingExpiryMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
        {
            // This middleware can be used for real-time checks if needed
            // Currently, the background service handles expiry
            await _next(context);
        }
    }
}
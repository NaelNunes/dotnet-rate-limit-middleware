using System.Collections.Concurrent;
using RateLimit.API.RateLimiting;


namespace RateLimit.API.Middlewares
{
    public class RateLimitMiddleware
    {
        private static readonly ConcurrentDictionary<string, RateLimitEntry> _requests = new();


        private readonly RequestDelegate _next;

        public RateLimitMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var ip = context.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrEmpty(ip))
            {
                await _next(context);
                return;
            }

            const int LIMIT = 10;
            var WINDOW = TimeSpan.FromMinutes(1);
            var now = DateTime.UtcNow;

            var entry = _requests.GetOrAdd(ip, _ =>
                new RateLimitEntry
                {
                    Count = 0,
                    WindowStart = now
                });

            lock (entry)
            {
                if (now - entry.WindowStart > WINDOW)
                {
                    entry.Count = 1;
                    entry.WindowStart = now;
                }
                else
                {
                    entry.Count++;

                    if (entry.Count > LIMIT)
                    {
                        context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                        context.Response.ContentType = "application/json";
                        context.Response.WriteAsync(
                            "{\"error\": \"Rate limit exceeded\"}"
                        );
                        return;
                    }
                }
            }

            await _next(context);
        }

    }

}

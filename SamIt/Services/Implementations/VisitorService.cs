using SamIt.Data;
using SamIt.Entities;
using SamIt.Services.Interfaces;

namespace SamIt.Services.Implementations
{
    public class VisitorService : IVisitorService
    {
        private readonly ApplicationDbContext _db;

        public VisitorService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task LogAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? "";

            // Ignore static files
            if (path.StartsWith("/css") ||
                path.StartsWith("/js") ||
                path.StartsWith("/lib") ||
                path.StartsWith("/images") ||
                path.StartsWith("/assets") ||
                path.StartsWith("/favicon"))
                return;

            var userAgent = context.Request.Headers.UserAgent.ToString();

            bool isBot =
                userAgent.Contains("bot", StringComparison.OrdinalIgnoreCase) ||
                userAgent.Contains("crawl", StringComparison.OrdinalIgnoreCase) ||
                userAgent.Contains("spider", StringComparison.OrdinalIgnoreCase);

            var visitor = new VisitorLog
            {
                VisitDate = DateTime.UtcNow,
                Url = path,
                Method = context.Request.Method,
                Referrer = context.Request.Headers.Referer.ToString(),
                IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "",
                UserAgent = userAgent,
                SessionId = context.Session.Id,
                IsBot = isBot
            };

            _db.VisitorLogs.Add(visitor);
            await _db.SaveChangesAsync();
        }
    }
}

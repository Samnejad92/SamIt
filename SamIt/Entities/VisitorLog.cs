namespace SamIt.Entities
{
    public class VisitorLog
    {
        public long Id { get; set; }

        public DateTime VisitDate { get; set; }

        public string Url { get; set; } = string.Empty;

        public string Method { get; set; } = string.Empty;

        public string? Referrer { get; set; }

        public string IpAddress { get; set; } = string.Empty;

        public string UserAgent { get; set; } = string.Empty;

        public string SessionId { get; set; } = string.Empty;

        public bool IsBot { get; set; }
    }
}

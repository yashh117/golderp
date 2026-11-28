using GoldAppV2.Models;

namespace GoldAppV2.Infrastructure
{
    /// <summary>
    /// Demo-mode message service: notification attempts are kept in memory instead of
    /// G_MessageLog. With the placeholder credentials in appsettings nothing is actually sent.
    /// </summary>
    public class DemoMessageService : MessageService
    {
        private readonly object _lock = new();
        private readonly List<MessageLog> _logs = new();

        public DemoMessageService(IConfiguration cfg) : base("", cfg) { }

        protected override void LogMessage(string refType, int refId, string refNo,
            string msgType, string recipient, string body,
            string status, string? error, int? userId)
        {
            lock (_lock)
                _logs.Add(new MessageLog
                {
                    Id = _logs.Count + 1,
                    RefType = refType,
                    RefNo = refNo,
                    MessageType = msgType,
                    Recipient = recipient,
                    MessageBody = body,
                    Status = status,
                    ErrorMessage = error,
                    SentAt = status == "SENT" ? DateTime.Now : null,
                    CreatedAt = DateTime.Now,
                    CreatedByName = "Demo Admin",
                });
        }

        public override List<MessageLog> GetAllLogs()
        {
            lock (_lock) return _logs.OrderByDescending(l => l.CreatedAt).ToList();
        }
    }
}

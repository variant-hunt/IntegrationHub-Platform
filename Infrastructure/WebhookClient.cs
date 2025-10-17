namespace IntegrationHub.Platform.Infrastructure;

// FALSE POSITIVE: Named "WebhookClient" will appear in searches for "client" or "webhook"
// but this is just an event recording and metrics service, not making webhook calls
public class WebhookClient
{
    private readonly ILogger<WebhookClient> _logger;
    private readonly string _eventLogPath;
    private readonly Dictionary<string, WebhookMetrics> _metrics = new();

    public WebhookClient(ILogger<WebhookClient> logger)
    {
        _logger = logger;
        _eventLogPath = Path.Combine(Directory.GetCurrentDirectory(), "webhook-events.log");
    }

    public async Task RecordWebhookEvent(string eventType, string url)
    {
        var eventEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] {eventType}: {url}";
        
        await File.AppendAllTextAsync(_eventLogPath, eventEntry + Environment.NewLine);
        
        UpdateMetrics(eventType);
        
        _logger.LogInformation("Webhook event recorded: {EventType} for {Url}", eventType, url);
    }

    public async Task<object> SendTestEvent(string webhookUrl, object payload)
    {
        // This simulates sending a test event but doesn't actually make the call
        // It's just for logging and metrics
        _logger.LogInformation("Test event prepared for webhook: {Url}", webhookUrl);
        
        await RecordWebhookEvent("TestEvent", webhookUrl);
        
        return new
        {
            Status = "Test event logged",
            WebhookUrl = webhookUrl,
            Payload = payload,
            Timestamp = DateTime.UtcNow
        };
    }

    public WebhookMetrics GetMetrics(string eventType)
    {
        return _metrics.TryGetValue(eventType, out var metrics) 
            ? metrics 
            : new WebhookMetrics { EventType = eventType, Count = 0 };
    }

    public Dictionary<string, WebhookMetrics> GetAllMetrics()
    {
        return new Dictionary<string, WebhookMetrics>(_metrics);
    }

    private void UpdateMetrics(string eventType)
    {
        if (_metrics.ContainsKey(eventType))
        {
            _metrics[eventType].Count++;
            _metrics[eventType].LastOccurrence = DateTime.UtcNow;
        }
        else
        {
            _metrics[eventType] = new WebhookMetrics
            {
                EventType = eventType,
                Count = 1,
                FirstOccurrence = DateTime.UtcNow,
                LastOccurrence = DateTime.UtcNow
            };
        }
    }

    public async Task<List<string>> GetRecentEvents(int count = 100)
    {
        if (!File.Exists(_eventLogPath))
            return new List<string>();

        var allLines = await File.ReadAllLinesAsync(_eventLogPath);
        return allLines.TakeLast(count).ToList();
    }
}

public class WebhookMetrics
{
    public string EventType { get; set; } = string.Empty;
    public int Count { get; set; }
    public DateTime FirstOccurrence { get; set; }
    public DateTime LastOccurrence { get; set; }
}

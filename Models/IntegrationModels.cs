namespace IntegrationHub.Platform.Models;

public class LegacyFetchRequest
{
    public string Endpoint { get; set; } = string.Empty;
    public string Method { get; set; } = "GET";
    public Dictionary<string, string>? Headers { get; set; }
    public string? Body { get; set; }
}

public class WebhookConfig
{
    public string Id { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public Dictionary<string, string>? Headers { get; set; }
    public bool IsActive { get; set; } = true;
}

public class WebhookTestRequest
{
    public string WebhookId { get; set; } = string.Empty;
    public object? TestPayload { get; set; }
}

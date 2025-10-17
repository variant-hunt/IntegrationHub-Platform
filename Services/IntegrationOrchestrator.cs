using IntegrationHub.Platform.Models;

namespace IntegrationHub.Platform.Services;

public class IntegrationOrchestrator
{
    private readonly LegacyConnector _legacyConnector;
    private readonly WebhookClient _webhookClient;
    private readonly ILogger<IntegrationOrchestrator> _logger;
    private readonly Dictionary<string, WebhookConfig> _webhookConfigs = new();

    public IntegrationOrchestrator(
        LegacyConnector legacyConnector,
        WebhookClient webhookClient,
        ILogger<IntegrationOrchestrator> logger)
    {
        _legacyConnector = legacyConnector;
        _webhookClient = webhookClient;
        _logger = logger;
    }

    public async Task<string> FetchFromLegacyEndpoint(
        string endpoint, 
        string method, 
        Dictionary<string, string>? headers,
        string? body)
    {
        _logger.LogInformation("Orchestrating legacy endpoint fetch: {Endpoint}", endpoint);
        
        try
        {
            var result = await _legacyConnector.FetchDataViaWebRequest(endpoint, method, headers, body);
            await _webhookClient.RecordWebhookEvent("LegacyFetchSuccess", endpoint);
            return result;
        }
        catch (Exception ex)
        {
            await _webhookClient.RecordWebhookEvent("LegacyFetchFailure", endpoint);
            _logger.LogError(ex, "Failed to fetch from legacy endpoint");
            throw;
        }
    }

    public async Task ConfigureWebhook(WebhookConfig config)
    {
        _logger.LogInformation("Configuring webhook: {WebhookId}", config.Id);
        
        _webhookConfigs[config.Id] = config;
        await _webhookClient.RecordWebhookEvent("WebhookConfigured", config.Url);
        
        _logger.LogInformation("Webhook configured successfully: {WebhookId}", config.Id);
    }

    public async Task<object> TestWebhook(string webhookId, object? testPayload)
    {
        _logger.LogInformation("Testing webhook: {WebhookId}", webhookId);
        
        if (!_webhookConfigs.TryGetValue(webhookId, out var config))
        {
            throw new KeyNotFoundException($"Webhook configuration not found: {webhookId}");
        }

        var result = await _webhookClient.SendTestEvent(config.Url, testPayload ?? new { Test = true });
        return result;
    }

    public Dictionary<string, object> GetSystemStatus()
    {
        return new Dictionary<string, object>
        {
            ["Status"] = "Online",
            ["WebhooksConfigured"] = _webhookConfigs.Count,
            ["Timestamp"] = DateTime.UtcNow,
            ["Version"] = "1.0.0"
        };
    }

    public async Task<List<Dictionary<string, object>>> HealthCheckEndpoints(List<string> endpoints)
    {
        var results = new List<Dictionary<string, object>>();

        foreach (var endpoint in endpoints)
        {
            try
            {
                var status = await _legacyConnector.ProbeEndpoint(endpoint);
                status["Endpoint"] = endpoint;
                results.Add(status);
            }
            catch (Exception ex)
            {
                results.Add(new Dictionary<string, object>
                {
                    ["Endpoint"] = endpoint,
                    ["Status"] = "Error",
                    ["Error"] = ex.Message
                });
            }
        }

        return results;
    }
}

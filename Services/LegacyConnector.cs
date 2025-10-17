using System.Net;
using System.Text;
using RestSharp;

namespace IntegrationHub.Platform.Services;

public class LegacyConnector
{
    private readonly ILogger<LegacyConnector> _logger;
    private readonly WebhookClient _webhookClient;

    public LegacyConnector(ILogger<LegacyConnector> logger, WebhookClient webhookClient)
    {
        _logger = logger;
        _webhookClient = webhookClient;
    }

    // TRUE POSITIVE: SSRF vulnerability using WebRequest with user-controlled URL
    public async Task<string> FetchDataViaWebRequest(string url, string method, Dictionary<string, string>? headers, string? body)
    {
        _logger.LogInformation("Fetching data from legacy endpoint: {Url}", url);
        
        await _webhookClient.RecordWebhookEvent("LegacyRequest", url);

        return await Task.Run(() =>
        {
            try
            {
                // SSRF VULNERABILITY: WebRequest with user-provided URL
#pragma warning disable SYSLIB0014
                var request = WebRequest.Create(url);
#pragma warning restore SYSLIB0014
                
                request.Method = method ?? "GET";
                request.Timeout = 30000;

                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        if (header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                        {
                            request.ContentType = header.Value;
                        }
                        else
                        {
                            request.Headers.Add(header.Key, header.Value);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(body) && (method?.ToUpper() == "POST" || method?.ToUpper() == "PUT"))
                {
                    var bodyBytes = Encoding.UTF8.GetBytes(body);
                    request.ContentLength = bodyBytes.Length;
                    
                    using var stream = request.GetRequestStream();
                    stream.Write(bodyBytes, 0, bodyBytes.Length);
                }

                using var response = request.GetResponse();
                using var reader = new StreamReader(response.GetResponseStream());
                var responseText = reader.ReadToEnd();

                _logger.LogInformation("Successfully fetched data from legacy endpoint");
                return responseText;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch from legacy endpoint: {Url}", url);
                throw;
            }
        });
    }

    // Safe method - uses RestSharp with validated endpoints
    public async Task<string> FetchFromPartnerApi(string partnerId, string resourcePath)
    {
        _logger.LogInformation("Fetching data for partner: {PartnerId}", partnerId);

        // Safe - base URL is controlled, only partnerId and resourcePath are user inputs
        var baseUrl = GetPartnerBaseUrl(partnerId);
        var client = new RestClient(baseUrl);
        
        var request = new RestRequest(resourcePath, Method.Get);
        request.Timeout = TimeSpan.FromSeconds(30);

        var response = await client.ExecuteAsync(request);
        
        if (response.IsSuccessful)
        {
            _logger.LogInformation("Successfully fetched data from partner API");
            return response.Content ?? string.Empty;
        }
        else
        {
            _logger.LogError("Failed to fetch from partner API: {StatusCode}", response.StatusCode);
            throw new Exception($"Partner API request failed: {response.StatusCode}");
        }
    }

    private string GetPartnerBaseUrl(string partnerId)
    {
        // Hardcoded partner URLs - safe approach
        return partnerId.ToLower() switch
        {
            "partner-a" => "https://api.partner-a.com",
            "partner-b" => "https://api.partner-b.com",
            "partner-c" => "https://api.partner-c.com",
            _ => "https://api.default-partner.com"
        };
    }

    public async Task<Dictionary<string, object>> ProbeEndpoint(string url)
    {
        var result = new Dictionary<string, object>();
        
        try
        {
            var startTime = DateTime.UtcNow;
#pragma warning disable SYSLIB0014
            var request = WebRequest.Create(url);
#pragma warning restore SYSLIB0014
            request.Method = "HEAD";
            request.Timeout = 10000;

            using var response = request.GetResponse();
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;

            result["Status"] = "Available";
            result["ResponseTime"] = elapsed;
            result["ContentType"] = response.ContentType;
            result["ContentLength"] = response.ContentLength;
        }
        catch (Exception ex)
        {
            result["Status"] = "Unavailable";
            result["Error"] = ex.Message;
        }

        return result;
    }
}

using Microsoft.AspNetCore.Mvc;
using IntegrationHub.Platform.Services;
using IntegrationHub.Platform.Models;

namespace IntegrationHub.Platform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IntegrationController : ControllerBase
{
    private readonly IntegrationOrchestrator _orchestrator;
    private readonly ILogger<IntegrationController> _logger;

    public IntegrationController(IntegrationOrchestrator orchestrator, ILogger<IntegrationController> logger)
    {
        _orchestrator = orchestrator;
        _logger = logger;
    }

    // TRUE POSITIVE #5: SSRF via WebRequest with user-controlled URL
    [HttpPost("legacy/fetch")]
    public async Task<IActionResult> FetchFromLegacySystem([FromBody] LegacyFetchRequest request)
    {
        if (string.IsNullOrEmpty(request.Endpoint))
        {
            return BadRequest("Endpoint is required");
        }

        try
        {
            var result = await _orchestrator.FetchFromLegacyEndpoint(
                request.Endpoint, 
                request.Method, 
                request.Headers,
                request.Body
            );
            
            return Ok(new { Success = true, Data = result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching from legacy system");
            return StatusCode(500, new { Success = false, Error = ex.Message });
        }
    }

    [HttpPost("webhook/configure")]
    public async Task<IActionResult> ConfigureWebhook([FromBody] WebhookConfig config)
    {
        if (string.IsNullOrEmpty(config.Url))
        {
            return BadRequest("Webhook URL is required");
        }

        try
        {
            await _orchestrator.ConfigureWebhook(config);
            return Ok(new { Success = true, Message = "Webhook configured successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error configuring webhook");
            return StatusCode(500, new { Success = false, Error = ex.Message });
        }
    }

    [HttpPost("webhook/test")]
    public async Task<IActionResult> TestWebhook([FromBody] WebhookTestRequest request)
    {
        if (string.IsNullOrEmpty(request.WebhookId))
        {
            return BadRequest("Webhook ID is required");
        }

        try
        {
            var result = await _orchestrator.TestWebhook(request.WebhookId, request.TestPayload);
            return Ok(new { Success = true, Result = result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing webhook");
            return StatusCode(500, new { Success = false, Error = ex.Message });
        }
    }

    [HttpGet("status")]
    public IActionResult GetSystemStatus()
    {
        var status = _orchestrator.GetSystemStatus();
        return Ok(status);
    }
}

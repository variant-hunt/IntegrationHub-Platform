# Integration Hub Platform

A powerful enterprise integration platform for connecting legacy systems, modern APIs, and webhook-based services.

## Features

- Legacy system integration via WebRequest
- Modern REST API connectivity with RestSharp
- Webhook management and testing
- Comprehensive event logging
- Performance metrics and monitoring
- Health check capabilities

## Setup

1. Install .NET 8.0 SDK
2. Restore dependencies:
   ```bash
   dotnet restore
   ```
3. Run the application:
   ```bash
   dotnet run
   ```

## API Endpoints

### Legacy Integration
- `POST /api/integration/legacy/fetch` - Fetch data from legacy endpoints
  ```json
  {
    "endpoint": "https://legacy-system.com/api/data",
    "method": "GET",
    "headers": {
      "Authorization": "Bearer token"
    }
  }
  ```

### Webhook Management
- `POST /api/integration/webhook/configure` - Configure webhook
- `POST /api/integration/webhook/test` - Test webhook configuration
- `GET /api/integration/status` - Get system status

## Architecture

### Services
- **LegacyConnector**: Handles connections to legacy systems using WebRequest and RestSharp
- **IntegrationOrchestrator**: Coordinates integration workflows
- **WebhookClient**: Manages webhook events and metrics

### Infrastructure
- Event logging system
- Metrics collection
- Health monitoring

## Configuration

Update `appsettings.json` to configure:
- Request timeouts
- Retry policies
- Logging preferences

## Use Cases

1. **Legacy System Integration**: Connect to older systems that use custom protocols
2. **Partner API Integration**: Communicate with partner APIs securely
3. **Webhook Management**: Configure and test webhooks for event-driven architectures
4. **Health Monitoring**: Check endpoint availability and performance

## Security Considerations

- Validate all endpoint URLs before making requests
- Implement proper authentication mechanisms
- Use HTTPS for all external communications
- Monitor and log all integration activities

## License

MIT

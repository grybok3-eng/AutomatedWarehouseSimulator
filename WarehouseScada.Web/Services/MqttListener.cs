using System.Buffers;
using System.Text;
using System.Text.Json;
using MQTTnet;

namespace WarehouseScada.Web.Services;

public sealed class MqttListener : BackgroundService
{
    private readonly LiveValueCache _cache;
    private readonly IConfiguration _config;
    private readonly ILogger<MqttListener> _logger;

    private sealed record MqttPayload(double value, string unit, DateTimeOffset measuredAtUtc);

    public MqttListener(LiveValueCache cache, IConfiguration config, ILogger<MqttListener> logger)
    {
        _cache = cache;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        string host = _config["Mqtt:Host"] ?? "127.0.0.1";
        int port = int.TryParse(_config["Mqtt:Port"], out int p) ? p : 1883;
        string topicFilter = _config["Mqtt:TopicFilter"] ?? "warehouse/1/sensors/#";

        var factory = new MqttClientFactory();
        using var client = factory.CreateMqttClient();

        client.ApplicationMessageReceivedAsync += e =>
        {
            try
            {
                string json = Encoding.UTF8.GetString(e.ApplicationMessage.Payload.ToArray());
                var data = JsonSerializer.Deserialize<MqttPayload>(json);
                if (data is not null)
                {
                    _cache.Update(new SensorReading(
                        e.ApplicationMessage.Topic,
                        data.value,
                        data.unit,
                        data.measuredAtUtc));
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse MQTT message on topic {Topic}", e.ApplicationMessage.Topic);
            }
            return Task.CompletedTask;
        };

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(host, port)
            .WithClientId($"warehouse-web-{Guid.NewGuid():N}"[..20])
            .Build();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!client.IsConnected)
                {
                    await client.ConnectAsync(options, stoppingToken);
                    await client.SubscribeAsync(topicFilter, cancellationToken: stoppingToken);
                    _logger.LogInformation("Connected to MQTT broker at {Host}:{Port} ({Filter})", host, port, topicFilter);
                }
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "MQTT connection failed, retrying in 5s...");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}

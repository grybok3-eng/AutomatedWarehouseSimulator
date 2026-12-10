using System.Buffers;
using System.Text;
using System.Text.Json;
using MQTTnet;
using WarehouseScada.Core.Entities;
using WarehouseScada.Web.Notifications;

namespace WarehouseScada.Web.Services;

public sealed class MqttListener : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly LiveValueCache _cache;
    private readonly ActuatorStateCache _actuatorCache;
    private readonly AlarmMonitor _alarms;
    private readonly IConfiguration _config;
    private readonly ILogger<MqttListener> _logger;

    private sealed record MqttPayload(double Value, string Unit, DateTimeOffset MeasuredAtUtc);
    private sealed record ActuatorPayload(bool IsOn, string Reason, DateTimeOffset ChangedAtUtc);

    public MqttListener(
        LiveValueCache cache,
        ActuatorStateCache actuatorCache,
        AlarmMonitor alarms,
        IConfiguration config,
        ILogger<MqttListener> logger)
    {
        _cache = cache;
        _actuatorCache = actuatorCache;
        _alarms = alarms;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        string host = _config["Mqtt:Host"] ?? "127.0.0.1";
        int port = int.TryParse(_config["Mqtt:Port"], out int p) ? p : 1883;
        string topicFilter = _config["Mqtt:TopicFilter"] ?? "warehouse/1/sensors/#";
        string actuatorFilter = _config["Mqtt:ActuatorTopicFilter"] ?? "warehouse/1/actuators/#";

        var factory = new MqttClientFactory();
        using var client = factory.CreateMqttClient();

        client.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                string topic = e.ApplicationMessage.Topic;
                string json = Encoding.UTF8.GetString(e.ApplicationMessage.Payload.ToArray());

                if (topic.Contains("/actuators/"))
                {
                    var actPayload = JsonSerializer.Deserialize<ActuatorPayload>(json, JsonOptions);
                    if (actPayload is not null)
                    {
                        _actuatorCache.Update(new ActuatorState
                        {
                            Topic = topic,
                            IsOn = actPayload.IsOn,
                            Reason = actPayload.Reason,
                            ChangedAtUtc = actPayload.ChangedAtUtc
                        });
                    }
                    return;
                }

                var data = JsonSerializer.Deserialize<MqttPayload>(json, JsonOptions);
                if (data is not null)
                {
                    var reading = new SensorReading(topic, data.Value, data.Unit, data.MeasuredAtUtc);
                    _cache.Update(reading);
                    await _alarms.CheckAsync(reading);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse MQTT message on topic {Topic}", e.ApplicationMessage.Topic);
            }
        };

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(host, port)
            .WithClientId($"warehouse-web-{Guid.NewGuid():N}"[..20])
            .Build();

        var subscribeOptions = factory.CreateSubscribeOptionsBuilder()
            .WithTopicFilter(topicFilter)
            .WithTopicFilter(actuatorFilter)
            .Build();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!client.IsConnected)
                {
                    await client.ConnectAsync(options, stoppingToken);
                    await client.SubscribeAsync(subscribeOptions, stoppingToken);
                    _logger.LogInformation("Connected to MQTT broker at {Host}:{Port} ({Filter}, {ActuatorFilter})", host, port, topicFilter, actuatorFilter);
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

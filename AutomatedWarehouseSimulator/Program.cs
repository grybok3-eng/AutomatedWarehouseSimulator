using System.Text;
using System.Text.Json;
using AutomatedWarehouseSimulator.Models;
using AutomatedWarehouseSimulator.Mqtt;
using MQTTnet;

Console.OutputEncoding = Encoding.UTF8;

int maxCycles = 10;
bool continuous = args.Contains("--continuous");
for (int i = 0; i < args.Length - 1; i++)
{
    if (args[i] == "--cycles" && int.TryParse(args[i + 1], out int parsed))
    {
        maxCycles = parsed;
    }
}

var warehouse = new WarehouseComplex();
var sensorConfigs = new List<SensorConfiguration>
{
    new(warehouse.StorageTemperature, "warehouse/1/sensors/storage/temperature", "°C"),
    new(warehouse.ColdZoneTemperature, "warehouse/1/sensors/coldzone/temperature", "°C"),
    new(warehouse.Humidity, "warehouse/1/sensors/storage/humidity", "%"),
    new(warehouse.Lighting, "warehouse/1/sensors/storage/illuminance", "lx"),
    new(warehouse.RackLoad, "warehouse/1/sensors/racks/load", "%"),
    new(warehouse.ConveyorSpeed, "warehouse/1/sensors/conveyor/speed", "m/s"),
    new(warehouse.Co2Level, "warehouse/1/sensors/air/co2", "ppm"),
    new(warehouse.GateStatus, "warehouse/1/sensors/gate/status", "state")
};

var factory = new MqttClientFactory();
using var mqttClient = factory.CreateMqttClient();

var options = new MqttClientOptionsBuilder()
    .WithTcpServer("127.0.0.1", 1883)
    .WithClientId($"warehouse-sim-{Guid.NewGuid():N}"[..20])
    .Build();

await mqttClient.ConnectAsync(options);
Console.WriteLine("Connected to MQTT broker at 127.0.0.1:1883");

int iteration = 0;
while (continuous || iteration < maxCycles)
{
    iteration++;
    Console.WriteLine($"\n--- Цикл публікації {iteration} ({DateTime.Now:HH:mm:ss}) ---");
    warehouse.RunCycle();

    foreach (var cfg in sensorConfigs)
    {
        string payload = JsonSerializer.Serialize(new
        {
            value = Math.Round(cfg.Sensor.Value, 2),
            unit = cfg.Unit,
            measuredAtUtc = DateTimeOffset.UtcNow
        });

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(cfg.Topic)
            .WithPayload(payload)
            .Build();

        await mqttClient.PublishAsync(message);
        Console.WriteLine($"  Published -> {cfg.Topic} {payload}");
    }

    if (continuous || iteration < maxCycles)
    {
        await Task.Delay(TimeSpan.FromSeconds(2));
    }
}

await mqttClient.DisconnectAsync();
Console.WriteLine("\nSimulation finished cleanly.");

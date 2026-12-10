using AutomatedWarehouseSimulator.Models.Sensors;
using AutomatedWarehouseSimulator.Models.Subsystems;

namespace AutomatedWarehouseSimulator.Models;

public sealed class WarehouseComplex
{
    public StorageTemperatureSensor StorageTemperature { get; } = new();
    public ColdZoneTemperatureSensor ColdZoneTemperature { get; } = new();
    public HumiditySensor Humidity { get; } = new();
    public LightingSensor Lighting { get; } = new();
    public RackLoadSensor RackLoad { get; } = new();
    public ConveyorSpeedSensor ConveyorSpeed { get; } = new();
    public Co2LevelSensor Co2Level { get; } = new();
    public GateStatusSensor GateStatus { get; } = new();

    public ClimateControlSystem Climate { get; } = new();
    public VentilationSystem Ventilation { get; } = new();
    public LightingControlSystem LightingControl { get; } = new();
    public ConveyorControlSystem Conveyor { get; } = new();
    public GateControlSystem GateControl { get; } = new();

    public IReadOnlyList<Sensor> Sensors =>
    [
        StorageTemperature,
        ColdZoneTemperature,
        Humidity,
        Lighting,
        RackLoad,
        ConveyorSpeed,
        Co2Level,
        GateStatus
    ];

    public IReadOnlyList<string> RunCycle()
    {
        foreach (var sensor in Sensors)
        {
            sensor.ReadValue();
        }

        return
        [
            Climate.Update(StorageTemperature.Value, ColdZoneTemperature.Value),
            Ventilation.Update(Co2Level.Value, Humidity.Value),
            LightingControl.Update(Lighting.Value),
            Conveyor.Update(RackLoad.Value, ConveyorSpeed.Value),
            GateControl.Update(GateStatus.Value, StorageTemperature.Value)
        ];
    }
}

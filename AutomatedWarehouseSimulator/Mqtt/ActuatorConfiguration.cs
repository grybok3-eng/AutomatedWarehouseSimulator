using AutomatedWarehouseSimulator.Systems;
using WarehouseScada.Core.Sensors;

namespace AutomatedWarehouseSimulator.Mqtt;

public sealed class ActuatorConfiguration
{
    public string Name { get; }
    public IActuator Actuator { get; }
    public Sensor ControlSensor { get; }
    public string Topic { get; }
    public double OnLevel { get; }
    public double OffLevel { get; }
    public bool OnWhenAbove { get; }
    public bool? PublishedState { get; set; }

    public ActuatorConfiguration(
        string name,
        IActuator actuator,
        Sensor controlSensor,
        string topic,
        double onLevel,
        double offLevel,
        bool onWhenAbove)
    {
        Name = name;
        Actuator = actuator;
        ControlSensor = controlSensor;
        Topic = topic;
        OnLevel = onLevel;
        OffLevel = offLevel;
        OnWhenAbove = onWhenAbove;
    }

    public string? Evaluate()
    {
        double value = ControlSensor.Value;
        if (!Actuator.IsOn && ShouldTurnOn(value))
        {
            Actuator.TurnOn();
            return $"{ControlSensor.Name} = {Math.Round(value, 1)}, {(OnWhenAbove ? "above" : "below")} {OnLevel}";
        }
        if (Actuator.IsOn && ShouldTurnOff(value))
        {
            Actuator.TurnOff();
            return $"{ControlSensor.Name} = {Math.Round(value, 1)}, back to normal ({OffLevel})";
        }
        return null;
    }

    private bool ShouldTurnOn(double value) => OnWhenAbove ? value >= OnLevel : value <= OnLevel;
    private bool ShouldTurnOff(double value) => OnWhenAbove ? value <= OffLevel : value >= OffLevel;
}

using WarehouseScada.Core;
using WarehouseScada.Web.Services;

namespace WarehouseScada.Web.Notifications;

public class AlarmMonitor
{
    private static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(1);
    private readonly SchemeConfigService _scheme;
    private readonly NotificationService _notifications;
    private readonly Dictionary<string, AlarmState> _states = new();
    private readonly object _lock = new();

    public AlarmMonitor(SchemeConfigService scheme, NotificationService notifications)
    {
        _scheme = scheme;
        _notifications = notifications;
    }

    public async Task CheckAsync(SensorReading reading)
    {
        SensorView? sensor = FindSensor(reading.Topic);
        if (sensor is null) return;

        string? message = null;
        lock (_lock)
        {
            AlarmState state = GetState(reading.Topic);
            bool exceeded = reading.Value > sensor.Max;
            string time = DateTime.Now.ToString("HH:mm:ss");

            if (exceeded)
            {
                state.Active = true;
                DateTime now = DateTime.UtcNow;
                if (!state.AlarmSent && now - state.LastAlarmSentUtc >= Cooldown)
                {
                    state.AlarmSent = true;
                    state.LastAlarmSentUtc = now;
                    message = $"АВАРІЯ {time}\n{sensor.Name}: {reading.Value:F1} {reading.Unit} (поріг {sensor.Max})";
                }
            }
            else if (state.Active)
            {
                state.Active = false;
                if (state.AlarmSent)
                {
                    state.AlarmSent = false;
                    message = $"НОРМА {time}\n{sensor.Name}: {reading.Value:F1} {reading.Unit} (поріг {sensor.Max})";
                }
            }
        }

        if (message is not null)
        {
            await _notifications.SendAsync(message);
        }
    }

    private SensorView? FindSensor(string topic) =>
        _scheme.GetSensors().FirstOrDefault(s => s.Topic == topic);

    private AlarmState GetState(string topic)
    {
        if (!_states.TryGetValue(topic, out var state))
        {
            state = new AlarmState();
            _states[topic] = state;
        }
        return state;
    }

    private sealed class AlarmState
    {
        public bool Active { get; set; }
        public bool AlarmSent { get; set; }
        public DateTime LastAlarmSentUtc { get; set; } = DateTime.MinValue;
    }
}

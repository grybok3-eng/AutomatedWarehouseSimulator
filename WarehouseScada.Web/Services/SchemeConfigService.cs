using WarehouseScada.Core;

namespace WarehouseScada.Web.Services;

public sealed class SchemeConfigService
{
    public IReadOnlyList<SensorView> GetSensors() =>
    [
        new SensorView { Name = "Температура основної зони", Topic = "warehouse/1/sensors/storage/temperature", X = 70, Y = 140 },
        new SensorView { Name = "Вологість повітря", Topic = "warehouse/1/sensors/storage/humidity", X = 230, Y = 140 },
        new SensorView { Name = "Освітленість", Topic = "warehouse/1/sensors/storage/illuminance", X = 395, Y = 140 },
        new SensorView { Name = "Завантаженість стелажів", Topic = "warehouse/1/sensors/racks/load", X = 70, Y = 265 },
        new SensorView { Name = "Швидкість конвеєра", Topic = "warehouse/1/sensors/conveyor/speed", X = 230, Y = 365 },
        new SensorView { Name = "Холодильна камера", Topic = "warehouse/1/sensors/coldzone/temperature", X = 615, Y = 140 },
        new SensorView { Name = "Концентрація CO2", Topic = "warehouse/1/sensors/air/co2", X = 615, Y = 335 },
        new SensorView { Name = "Стан воріт рампи", Topic = "warehouse/1/sensors/gate/status", X = 615, Y = 425 }
    ];
}

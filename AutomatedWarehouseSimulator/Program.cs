using System.Text;
using AutomatedWarehouseSimulator.Models;

Console.OutputEncoding = Encoding.UTF8;
var warehouse = new WarehouseComplex();

Console.WriteLine("=== Симулятор складського комплексу (Варіант 18) ===");
for (int cycle = 1; cycle <= 3; cycle++)
{
    Console.WriteLine($"\n--- Цикл {cycle} ({DateTime.Now:HH:mm:ss}) ---");
    var statuses = warehouse.RunCycle();
    foreach (var sensor in warehouse.Sensors)
    {
        Console.WriteLine($"  {sensor.Name}: {sensor.Value} {sensor.Unit}");
    }
    Console.WriteLine("  Стан підсистем:");
    foreach (var st in statuses)
    {
        Console.WriteLine($"    * {st}");
    }
    await Task.Delay(500);
}

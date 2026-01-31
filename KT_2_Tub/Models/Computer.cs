namespace BuilderPatternExample.Models;


public class Computer
{
    public string CPU { get; set; } = string.Empty;
    public string GPU { get; set; } = string.Empty;
    public string RAM { get; set; } = string.Empty;
    public string Storage { get; set; } = string.Empty;
    public string OperatingSystem { get; set; } = string.Empty;
    public bool HasCoolingSystem { get; set; }
    public bool HasWiFi { get; set; }
    public bool HasBluetooth { get; set; }
    public List<string> AdditionalComponents { get; set; } = new();

    public void DisplayConfiguration()
    {
        Console.WriteLine("\n=== Конфигурация компьютера ===");
        Console.WriteLine($"Процессор: {CPU}");
        Console.WriteLine($"Видеокарта: {GPU}");
        Console.WriteLine($"Оперативная память: {RAM}");
        Console.WriteLine($"Хранилище: {Storage}");
        Console.WriteLine($"Операционная система: {OperatingSystem}");
        Console.WriteLine($"Система охлаждения: {(HasCoolingSystem ? "Да" : "Нет")}");
        Console.WriteLine($"Wi-Fi: {(HasWiFi ? "Да" : "Нет")}");
        Console.WriteLine($"Bluetooth: {(HasBluetooth ? "Да" : "Нет")}");

        if (AdditionalComponents.Any())
        {
            Console.WriteLine("Дополнительные компоненты:");
            foreach (var component in AdditionalComponents)
            {
                Console.WriteLine($"  - {component}");
            }
        }
        Console.WriteLine("===============================\n");
    }
}

using BuilderPatternExample.Models;
using KT_2_Tub.Biulders;

namespace BuilderPatternExample.Builders;

public class OfficeComputerBuilder : IComputerBuilder
{
    private Computer _computer = new();

    public OfficeComputerBuilder()
    {
        Reset();
    }

    public void Reset()
    {
        _computer = new Computer();
    }

    public void SetCPU()
    {
        _computer.CPU = "Intel Core i5-13400 (2.5 GHz, 10 ядер)";
    }

    public void SetGPU()
    {
        _computer.GPU = "Intel UHD Graphics 730";
    }

    public void SetRAM()
    {
        _computer.RAM = "16GB DDR4 3200MHz";
    }

    public void SetStorage()
    {
        _computer.Storage = "512GB NVMe SSD";
    }

    public void SetOperatingSystem()
    {
        _computer.OperatingSystem = "Windows 11 Home";
    }

    public void SetCoolingSystem()
    {
        _computer.HasCoolingSystem = false; // Стандартное охлаждение
    }

    public void SetConnectivity()
    {
        _computer.HasWiFi = true;
        _computer.HasBluetooth = true;
    }

    public void AddAdditionalComponents()
    {
        _computer.AdditionalComponents.AddRange(new[]
        {
            "Офисный монитор 24\"",
            "Принтер",
            "Веб-камера"
        });
    }

    public Computer GetResult()
    {
        Computer result = _computer;
        Reset();
        return result;
    }
}
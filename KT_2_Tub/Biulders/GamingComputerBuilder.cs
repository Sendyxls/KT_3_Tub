using BuilderPatternExample.Models;
using KT_2_Tub.Biulders;

namespace BuilderPatternExample.Builders;

public class GamingComputerBuilder : IComputerBuilder
{
    private Computer _computer = new();

    public GamingComputerBuilder()
    {
        Reset();
    }

    public void Reset()
    {
        _computer = new Computer();
    }

    public void SetCPU()
    {
        _computer.CPU = "Intel Core i9-14900K (3.2 GHz, 24 ядра)";
    }

    public void SetGPU()
    {
        _computer.GPU = "NVIDIA GeForce RTX 4090 24GB";
    }

    public void SetRAM()
    {
        _computer.RAM = "32GB DDR5 6000MHz";
    }

    public void SetStorage()
    {
        _computer.Storage = "2TB NVMe SSD + 4TB HDD";
    }

    public void SetOperatingSystem()
    {
        _computer.OperatingSystem = "Windows 11 Pro";
    }

    public void SetCoolingSystem()
    {
        _computer.HasCoolingSystem = true;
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
            "RGB подсветка корпуса",
            "Жидкостное охлаждение CPU",
            "Игровая мышь и клавиатура",
            "Монитор 240Hz 27\""
        });
    }

    public Computer GetResult()
    {
        Computer result = _computer;
        Reset();
        return result;
    }
}
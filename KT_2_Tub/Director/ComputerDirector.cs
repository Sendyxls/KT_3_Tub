using BuilderPatternExample.Builders;
using BuilderPatternExample.Models;

namespace BuilderPatternExample.Director;


public class ComputerDirector
{
    private IComputerBuilder _builder;

    public ComputerDirector(IComputerBuilder builder)
    {
        _builder = builder;
    }

    public void SetBuilder(IComputerBuilder builder)
    {
        _builder = builder;
    }

    public void BuildBasicComputer()
    {
        Console.WriteLine("Сборка базового компьютера...");
        _builder.SetCPU();
        _builder.SetGPU();
        _builder.SetRAM();
        _builder.SetStorage();
        _builder.SetOperatingSystem();
    }

    public void BuildFullComputer()
    {
        Console.WriteLine("Сборка полной конфигурации компьютера...");
        _builder.SetCPU();
        _builder.SetGPU();
        _builder.SetRAM();
        _builder.SetStorage();
        _builder.SetOperatingSystem();
        _builder.SetCoolingSystem();
        _builder.SetConnectivity();
        _builder.AddAdditionalComponents();
    }

    public void BuildBudgetComputer()
    {
        Console.WriteLine("Сборка бюджетного компьютера...");
        _builder.SetCPU();
        _builder.SetGPU();
        _builder.SetRAM();
        _builder.SetStorage();
        _builder.SetOperatingSystem();
        _builder.SetConnectivity();
    }

    public void BuildCustomComputer(List<Action> steps)
    {
        Console.WriteLine("Сборка компьютера по индивидуальным требованиям...");
        foreach (var step in steps)
        {
            step();
        }
    }
}
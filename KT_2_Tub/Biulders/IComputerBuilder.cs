using BuilderPatternExample.Models;

namespace BuilderPatternExample.Builders;

public interface IComputerBuilder
{
    void SetCPU();
    void SetGPU();
    void SetRAM();
    void SetStorage();
    void SetOperatingSystem();
    void SetCoolingSystem();
    void SetConnectivity();
    void AddAdditionalComponents();
    Computer GetResult();
}
using BuilderPatternExample.Builders;
using BuilderPatternExample.Director;
using BuilderPatternExample.Models;

Console.WriteLine("=== Демонстрация паттерна 'Строитель' для сборки компьютеров ===\n");


var gamingBuilder = new GamingComputerBuilder();
var officeBuilder = new OfficeComputerBuilder();


var director = new ComputerDirector(gamingBuilder);


Console.WriteLine("1. Игровой компьютер (полная конфигурация):");
director.SetBuilder(gamingBuilder);
director.BuildFullComputer();
var gamingComputer = gamingBuilder.GetResult();
gamingComputer.DisplayConfiguration();


Console.WriteLine("2. Офисный компьютер (базовая конфигурация):");
director.SetBuilder(officeBuilder);
director.BuildBasicComputer();
var officeComputer = officeBuilder.GetResult();
officeComputer.DisplayConfiguration();


Console.WriteLine("3. Бюджетный офисный компьютер:");
director.SetBuilder(officeBuilder);
director.BuildBudgetComputer();
var budgetOfficeComputer = officeBuilder.GetResult();
budgetOfficeComputer.DisplayConfiguration();


Console.WriteLine("4. Сборка игрового компьютера без директора:");
gamingBuilder.SetCPU();
gamingBuilder.SetGPU();
gamingBuilder.SetRAM();
gamingBuilder.SetStorage();
gamingBuilder.SetOperatingSystem();
gamingBuilder.AddAdditionalComponents();
var customGamingComputer = gamingBuilder.GetResult();
customGamingComputer.DisplayConfiguration();


Console.WriteLine("5. Кастомная сборка компьютера:");
var customSteps = new List<Action>
{
    () => gamingBuilder.SetCPU(),
    () => gamingBuilder.SetRAM(),
    () => gamingBuilder.SetStorage(),
    () => gamingBuilder.SetOperatingSystem(),
    () => gamingBuilder.SetConnectivity()
};

director.SetBuilder(gamingBuilder);
director.BuildCustomComputer(customSteps);
var customComputer = gamingBuilder.GetResult();
customComputer.DisplayConfiguration();


Console.WriteLine("=== Сравнение конфигураций ===");
Console.WriteLine("\nРазличия в логике сборки:");
Console.WriteLine("1. Игровой компьютер:");
Console.WriteLine("   - Мощный процессор и видеокарта для игр");
Console.WriteLine("   - Большой объем быстрой памяти");
Console.WriteLine("   - Дополнительное охлаждение");
Console.WriteLine("   - RGB подсветка и игровые аксессуары");

Console.WriteLine("\n2. Офисный компьютер:");
Console.WriteLine("   - Сбалансированный процессор для офисных задач");
Console.WriteLine("   - Интегрированная видеокарта");
Console.WriteLine("   - Достаточный объем памяти для работы");
Console.WriteLine("   - Офисные аксессуары (принтер, веб-камера)");

Console.WriteLine("\nПреимущества паттерна 'Строитель':");
Console.WriteLine("- Пошаговая сборка сложных объектов");
Console.WriteLine("- Разделение процесса сборки от представления");
Console.WriteLine("- Создание различных представлений одного объекта");
Console.WriteLine("- Упрощение кода создания объектов");
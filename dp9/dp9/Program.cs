// See https://aka.ms/new-console-template for more information
Console.WriteLine("Template Method");

// Demonstrace použití
Console.WriteLine("=== SYSTÉM CHYTRÉHO TERMOSTATU ===\n");

// Přepnutí na obrazovku nastavení teploty
ThermostatScreen screen1 = new TemperatureSettingScreen(22);
screen1.Display();

Console.WriteLine("\n--- Přepínám obrazovku ---\n");

// Přepnutí na úsporný režim
ThermostatScreen screen2 = new EcoModeScreen(true);
screen2.Display();

Console.WriteLine("\n--- Přepínám obrazovku ---\n");

// Přepnutí na plánování
ThermostatScreen screen3 = new ScheduleScreen("Denní režim");
screen3.Display();

Console.WriteLine("\n=== Všechny obrazovky bezpečně zobrazeny ===");

// Abstraktní třída definující pevný protokol pro obrazovky termostatu
abstract class ThermostatScreen
{
    // Template Method - definuje pevný třífázový proces
    public void Display()
    {
        InitializeHardware();
        RenderContent();
        ReleaseMemory();
    }

    // Krok 1: Inicializace hardwaru - napevno implementováno
    private void InitializeHardware()
    {
        Console.WriteLine("[SYSTEM] Připojování k senzorům...");
        Console.WriteLine("[SYSTEM] Hardware inicializován");
    }

    // Krok 2: Vykreslení obsahu - musí implementovat každá konkrétní obrazovka
    protected abstract void RenderContent();

    // Krok 3: Uvolnění paměti - napevno implementováno
    private void ReleaseMemory()
    {
        Console.WriteLine("[SYSTEM] Odpojování senzorů...");
        Console.WriteLine("[SYSTEM] Paměť uvolněna");
    }
}

// Konkrétní obrazovka: Nastavení teploty
class TemperatureSettingScreen : ThermostatScreen
{
    private int targetTemperature;

    public TemperatureSettingScreen(int temperature)
    {
        targetTemperature = temperature;
    }

    protected override void RenderContent()
    {
        Console.WriteLine("╔═══════════════════════════╗");
        Console.WriteLine("║   NASTAVENÍ TEPLOTY       ║");
        Console.WriteLine("╠═══════════════════════════╣");
        Console.WriteLine($"║   Cílová teplota: {targetTemperature}°C   ║");
        Console.WriteLine("╚═══════════════════════════╝");
    }
}

// Konkrétní obrazovka: Úsporný režim
class EcoModeScreen : ThermostatScreen
{
    private bool isActive;

    public EcoModeScreen(bool active)
    {
        isActive = active;
    }

    protected override void RenderContent()
    {
        Console.WriteLine("╔═══════════════════════════╗");
        Console.WriteLine("║     ÚSPORNÝ REŽIM         ║");
        Console.WriteLine("╠═══════════════════════════╣");
        Console.WriteLine($"║   Status: {(isActive ? "AKTIVNÍ ✓" : "NEAKTIVNÍ")}      ║");
        Console.WriteLine("╚═══════════════════════════╝");
    }
}

// Konkrétní obrazovka: Plánování
class ScheduleScreen : ThermostatScreen
{
    private string scheduleName;

    public ScheduleScreen(string name)
    {
        scheduleName = name;
    }

    protected override void RenderContent()
    {
        Console.WriteLine("╔═══════════════════════════╗");
        Console.WriteLine("║      PLÁNOVÁNÍ            ║");
        Console.WriteLine("╠═══════════════════════════╣");
        Console.WriteLine($"║   Režim: {scheduleName,-15} ║");
        Console.WriteLine("╚═══════════════════════════╝");
    }
}

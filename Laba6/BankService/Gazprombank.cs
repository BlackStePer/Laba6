namespace Laba6.BankService;

/// <summary>
/// Класс Гаспромбанка(Мошеннической конторы)
/// </summary>
public class Gazprombank : IBankService
{
    public string Name => "Газпромбанк";

    public double CalculateSalary(double baseSalary)
    {
        return baseSalary * 0.985;
    }
}

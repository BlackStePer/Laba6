namespace Laba6.BankService;

/// <summary>
/// Класс Сбербанка(Мошеннической конторы)
/// </summary>
public class Sberbank : IBankService
{
    public string Name => "Сбербанк";

    public double CalculateSalary(double baseSalary)
    {
        return baseSalary * 0.99;
    }
}
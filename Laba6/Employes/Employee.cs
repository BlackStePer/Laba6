using Laba6.BankService;

namespace Laba6.Employes;

/// <summary>
/// Базовый абстрактный класс рабочего
/// </summary>
public abstract class Employee
{
    public virtual string Name { get; set; }
    public virtual double BaseSalary { get; set; }
    public virtual IBankService BankService { get; set; }

    /// <summary>
    /// Возвращает информацию о сотруднике
    /// </summary>
    /// <returns>Информация о сотруднике</returns>
    public abstract string GetInfo();

    /// <summary>
    /// Возвращает зарплату сотрудника, обратившись к банку
    /// </summary>
    /// <returns>Конечная зарплата</returns>
    public virtual double CalculateSalary()
    {
        if (BankService is null)
            return BaseSalary;

        return BankService.CalculateSalary(BaseSalary);
    }
}

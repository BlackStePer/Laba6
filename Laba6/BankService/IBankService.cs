namespace Laba6.BankService;

/// <summary>
/// Интерфейс банковской конторы
/// </summary>
public interface IBankService
{
    string Name { get; }

    /// <summary>
    /// Возвращает зарплату сотрудника с учетом комиссии банка
    /// </summary>
    /// <param name="baseSalary">Зарплата без вычета</param>
    /// <returns>Зарплата с вычетом</returns>
    double CalculateSalary(double baseSalary);
}
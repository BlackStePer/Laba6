using Laba6.BankService;
using Laba6.Employes;

namespace Laba6.EmployeeDecorator;
/// <summary>
/// Класс декоратора для класса сотрудника
/// </summary>
public abstract class EmployeeDecorator : Employee
{
    public Employee Employee { get; protected set; }

    protected EmployeeDecorator(Employee employee)
    {
        Employee = employee;
    }

    public override string Name
    {
        get => Employee.Name;
        set => Employee.Name = value;
    }

    public override double BaseSalary
    {
        get => Employee.BaseSalary;
        set => Employee.BaseSalary = value;
    }

    public override IBankService BankService
    {
        get => Employee.BankService;
        set => Employee.BankService = value;
    }
    public override string GetInfo()
    {
        return Employee.GetInfo();
    }

    public override double CalculateSalary()
    {
        return Employee.CalculateSalary();
    }
}

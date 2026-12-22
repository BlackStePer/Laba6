using Laba6.BankService;
using Laba6.EmployeeDecorator;
using Laba6.Employes;

/// <summary>
/// Точка входа в программу
/// </summary>
public class Program
{
    /// <summary>
    /// Точка входа в программу
    /// </summary>
    /// <param name="args">Мама Виктора</param>
    public static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>();

        employees.Add(new Engineer
        {
            Name = "Алексей Степанович Зайцев",
            BaseSalary = 526759.01,
            BankService = new Sberbank()
        });

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=-= УЧЁТ СОТРУДНИКОВ =-=\n");
            ShowEmployees(employees);

            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1. Добавить нового сотрудника");
            Console.WriteLine("2. Добавить сертификат английского");
            Console.WriteLine("3. Добавить учёную степень");
            Console.WriteLine("4. Сменить банк сотрудника");
            Console.WriteLine("0. Выход");
            Console.Write("\nВаш выбор: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddEmployee(employees);
                    break;
                case "2":
                    AddEnglishDecorator(employees);
                    break;
                case "3":
                    AddDegreeDecorator(employees);
                    break;
                case "4":
                    ChangeBankStrategy(employees);
                    break;
                case "0":
                    return;
                default:
                    Pause("Неверный ввод. Попробуйте снова.");
                    break;
            }
        }
    }


    private static void ShowEmployees(List<Employee> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("Список сотрудников пуст.");
            return;
        }

        for (int i = 0; i < list.Count; i++)
        {
            var emp = list[i];
            string bankName = emp.BankService?.Name ?? "Не выбран";
            Console.WriteLine($"[{i + 1}] {emp.GetInfo()}");
            Console.WriteLine($"    Оклад: {emp.BaseSalary:F2} руб. | Банк: {bankName} | На руки: {emp.CalculateSalary():F2} руб.");
        }
    }

    private static void AddEmployee(List<Employee> list)
    {
        Console.Clear();
        Console.WriteLine("=-= Добавление сотрудника =-=");
        Console.Write("Введите ФИО: ");
        string name = Console.ReadLine() ?? "Без имени";

        Console.Write("Введите базовый оклад: ");
        if (!double.TryParse(Console.ReadLine(), out double salary) || salary < 0)
        {
            Pause("Некорректная сумма оклада.");
            return;
        }

        Console.WriteLine("Выберите должность: 1 - Инженер, 2 - Менеджер, 3 - Учёный");
        string? roleChoice = Console.ReadLine();

        Employee emp = roleChoice switch
        {
            "1" => new Engineer(),
            "2" => new Manager(),
            "3" => new Scientist(),
            _ => new Engineer()
        };

        emp.Name = name;
        emp.BaseSalary = salary;
        emp.BankService = ChooseBank();

        list.Add(emp);
        Pause("Сотрудник успешно добавлен!");
    }

    private static IBankService ChooseBank()
    {
        Console.WriteLine("Выберите банк: 1 - Сбербанк (комиссия 1%), 2 - Газпромбанк (комиссия 1.5%)");
        string? bankChoice = Console.ReadLine();
        return bankChoice == "2" ? new Gazprombank() : new Sberbank();
    }

    private static int SelectEmployeeIndex(List<Employee> list)
    {
        if (list.Count == 0)
        {
            Pause("Сначала добавьте хотя бы одного сотрудника.");
            return -1;
        }

        Console.Write("\nВведите номер сотрудника из списка: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= list.Count)
        {
            return index - 1;
        }

        Pause("Некорректный номер сотрудника.");
        return -1;
    }

    private static void AddEnglishDecorator(List<Employee> list)
    {
        int index = SelectEmployeeIndex(list);
        if (index == -1) return;

        Console.Write("Название экзамена: ");
        string exam = Console.ReadLine() ?? "Не указано";

        Console.Write("Год получения сертификата: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Pause("Некорректный год.");
            return;
        }

        list[index] = new IntermediateEnglishCertificate(list[index], exam, year);
        Pause("Сертификат английского успешно добавлен!");
    }

    private static void AddDegreeDecorator(List<Employee> list)
    {
        int index = SelectEmployeeIndex(list);
        if (index == -1) return;

        Console.Write("Область наук: ");
        string area = Console.ReadLine() ?? "Не указано";

        Console.Write("Тема диссертации: ");
        string title = Console.ReadLine() ?? "Без темы";

        Console.Write("Год защиты: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Pause("Некорректный год.");
            return;
        }

        list[index] = new AcademicDegree(list[index], area, title, year);
        Pause("Учёная степень успешно добавлена!");
    }

    private static void ChangeBankStrategy(List<Employee> list)
    {
        int index = SelectEmployeeIndex(list);
        if (index == -1) return;

        list[index].BankService = ChooseBank();
        Pause("Банковский сервис обновлён, зарплата пересчитана.");
    }

    private static void Pause(string message)
    {
        Console.WriteLine($"\n{message} Нажмите Enter для продолжения...");
        Console.ReadLine();
    }
}
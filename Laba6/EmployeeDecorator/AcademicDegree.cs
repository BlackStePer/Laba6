using Laba6.Employes;

namespace Laba6.EmployeeDecorator;

/// <summary>
/// Декоратор добавляеющий академическую стипендию сотруднику
/// </summary>
public class AcademicDegree : EmployeeDecorator
{
    public string DissertationTitle { get; set; }
    public int Year { get; set; }
    public string ScienceArea { get; set; }

    public AcademicDegree(Employee employee, string scienceArea, string dissertationTitle, int year) : base(employee)
    {
        ScienceArea = scienceArea;
        DissertationTitle = dissertationTitle;
        Year = year;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()} | Учёная степень: {ScienceArea}, тема: «{DissertationTitle}» ({Year} г.)";
    }
}

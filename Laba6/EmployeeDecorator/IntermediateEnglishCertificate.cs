using Laba6.Employes;

namespace Laba6.EmployeeDecorator;
/// <summary>
/// Декоратор добавляющий сотруднику англичанское образование
/// </summary>
public class IntermediateEnglishCertificate : EmployeeDecorator
{
    public string ExaminationTitle { get; set; }
    public int YearOfSertificate { get; set; }

    public IntermediateEnglishCertificate(Employee employee, string examinationTitle, int yearOfSertificate) : base(employee)
    {
        ExaminationTitle = examinationTitle;
        YearOfSertificate = yearOfSertificate;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()} | Английский: Intermediate (Cертификат: {ExaminationTitle}, {YearOfSertificate} г.)";
    }
}

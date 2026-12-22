namespace Laba6.Employes;

/// <summary>
/// Класс ученого(В какушках моченого)
/// </summary>
public class Scientist : Employee
{
    public override string GetInfo()
    {
        return $"{Name} — Учёный";
    }
}

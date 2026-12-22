namespace Laba6.Employes;

/// <summary>
/// Класс инженера(От слова инжир)
/// </summary>
public class Engineer : Employee
{
    public override string GetInfo()
    {
        return $"{Name} — Инженер";
    }
}


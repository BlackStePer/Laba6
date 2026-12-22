namespace Laba6.Employes;
/// <summary>
/// Класс Мэнеджер(АНТИПАТЕРН)
/// </summary>
public class Manager : Employee
{
    public override string GetInfo()
    {
        return $"{Name} — Менеджер";
    }
}

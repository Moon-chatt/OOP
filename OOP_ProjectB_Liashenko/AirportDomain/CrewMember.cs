using System.Text.RegularExpressions;

public class CrewMember : Person
{
    private static readonly Regex LicenseRegex = new Regex(@"^[A-Z]{2}\d{4}$");
    private CrewRole role;
    private string licenseNumber = string.Empty;

    public CrewRole Role
    {
        get => role;
        set
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(nameof(Role), "Невідома посада.");
            role = value;
        }
    }

    public string LicenseNumber
    {
        get => licenseNumber;
        set
        {
            if (value is null || !LicenseRegex.IsMatch(value))
                throw new FormatException("Номер ліцензії має формат: 2 великі літери та 4 цифри.");
            licenseNumber = value;
        }
    }

    public override string Category => "Екіпаж";
    public override int MinAge => 18;

    public CrewMember(string firstName, string lastName, DateTime birthDate, CrewRole role, string licenseNumber)
        : base(firstName, lastName, birthDate)
    {
        Role = role;
        LicenseNumber = licenseNumber;
    }

    public override void PrintToDisplay()
    {
        base.PrintToDisplay();
        Console.WriteLine($"  Посада: {Role}, ліцензія: {LicenseNumber}");
    }
}

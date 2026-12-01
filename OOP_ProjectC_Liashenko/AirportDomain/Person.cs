public abstract class Person : IPerson, IPrintable
{
    private string firstName = string.Empty;
    private string lastName = string.Empty;
    private DateTime birthDate;

    public string FirstName
    {
        get => firstName;
        set => firstName = RequireText(value, nameof(FirstName));
    }

    public string LastName
    {
        get => lastName;
        set => lastName = RequireText(value, nameof(LastName));
    }

    public DateTime BirthDate
    {
        get => birthDate;
        set
        {
            if (value.Date > DateTime.Today)
                throw new ArgumentOutOfRangeException(nameof(BirthDate), "Дата народження не може бути в майбутньому.");
            if (CalculateAge(value) < MinAge)
                throw new ArgumentOutOfRangeException(nameof(BirthDate), $"Вік має бути не менше {MinAge} років.");
            birthDate = value;
        }
    }

    public abstract string Category { get; }

    public abstract int MinAge { get; }

    protected Person(string firstName, string lastName, DateTime birthDate)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
    }

    public string GetFullName()
    {
        return $"{LastName} {FirstName}";
    }

    public int GetAge()
    {
        return CalculateAge(BirthDate);
    }

    public virtual void PrintToDisplay()
    {
        Console.WriteLine($"{Category}: {GetFullName()}, вік {GetAge()}");
    }

    public override string ToString()
    {
        return $"{Category}: {GetFullName()}";
    }

    private static string RequireText(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Значення не може бути порожнім.", paramName);
        return value;
    }

    private static int CalculateAge(DateTime birth)
    {
        DateTime today = DateTime.Today;
        int age = today.Year - birth.Year;
        if (birth.Date > today.AddYears(-age))
            age--;
        return age;
    }
}

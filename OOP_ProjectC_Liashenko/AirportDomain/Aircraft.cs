using System.Text.RegularExpressions;

public class Aircraft : ICloneable, IComparable<Aircraft>
{
    private static readonly Regex RegistrationRegex = new Regex(@"^[A-Z]{1,2}-[A-Z0-9]{3,5}$");
    private string model = string.Empty;
    private string registrationNumber = string.Empty;
    private int capacity;

    public string Model
    {
        get => model;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Модель не може бути порожньою.", nameof(Model));
            model = value;
        }
    }

    public string RegistrationNumber
    {
        get => registrationNumber;
        set
        {
            if (value is null || !RegistrationRegex.IsMatch(value))
                throw new FormatException("Неправильний формат бортового номера.");
            registrationNumber = value;
        }
    }

    public int Capacity
    {
        get => capacity;
        set
        {
            if (value < 10 || value > 850)
                throw new ArgumentOutOfRangeException(nameof(Capacity), "Місткість має бути від 10 до 850.");
            capacity = value;
        }
    }

    public Aircraft(string model, string registrationNumber, int capacity)
    {
        Model = model;
        RegistrationNumber = registrationNumber;
        Capacity = capacity;
    }

    public Aircraft Clone()
    {
        return new Aircraft(Model, RegistrationNumber, Capacity);
    }

    object ICloneable.Clone()
    {
        return Clone();
    }

    public int CompareTo(Aircraft? other)
    {
        if (other is null)
            return 1;
        return Capacity.CompareTo(other.Capacity);
    }
}

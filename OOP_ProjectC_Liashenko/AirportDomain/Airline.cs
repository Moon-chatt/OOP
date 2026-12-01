using System.Collections;
using System.Text.RegularExpressions;

public class Airline : IEnumerable<Aircraft>
{
    private static readonly Regex CodeRegex = new Regex(@"^[A-Z0-9]{2,3}$");
    private readonly List<Aircraft> fleet = new List<Aircraft>();
    private string name = string.Empty;
    private string code = string.Empty;

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Назва не може бути порожньою.", nameof(Name));
            name = value;
        }
    }

    public string Code
    {
        get => code;
        set
        {
            if (value is null || !CodeRegex.IsMatch(value))
                throw new FormatException("Код авіакомпанії: 2-3 великі літери або цифри.");
            code = value;
        }
    }

    public IReadOnlyList<Aircraft> Fleet => fleet;

    public Airline(string name, string code)
    {
        Name = name;
        Code = code;
    }

    public void AddAircraft(Aircraft aircraft)
    {
        if (aircraft is null)
            throw new ArgumentNullException(nameof(aircraft));
        if (fleet.Any(a => a.RegistrationNumber == aircraft.RegistrationNumber))
            throw new InvalidOperationException("Літак з таким бортовим номером уже є у флоті.");
        fleet.Add(aircraft);
    }

    public bool RemoveAircraft(string registrationNumber)
    {
        Aircraft? aircraft = FindAircraft(registrationNumber);
        return aircraft is not null && fleet.Remove(aircraft);
    }

    public Aircraft? FindAircraft(string registrationNumber)
    {
        return fleet.Find(a => a.RegistrationNumber == registrationNumber);
    }

    public int GetTotalCapacity()
    {
        return fleet.Sum(a => a.Capacity);
    }

    public IEnumerator<Aircraft> GetEnumerator()
    {
        return fleet.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void ForEachAircraft(Action<Aircraft> action)
    {
        if (action is null)
            throw new ArgumentNullException(nameof(action));
        foreach (Aircraft aircraft in fleet.ToList())
            action(aircraft);
    }

    public List<Aircraft> GetAircraftWhere(Predicate<Aircraft> match)
    {
        if (match is null)
            throw new ArgumentNullException(nameof(match));
        return fleet.FindAll(match);
    }
}

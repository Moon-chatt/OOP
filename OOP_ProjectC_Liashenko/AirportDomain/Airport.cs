using System.Text.RegularExpressions;

public class Airport
{
    private static readonly Regex IataRegex = new Regex(@"^[A-Z]{3}$");
    private readonly List<Terminal> terminals = new List<Terminal>();
    private readonly List<Flight> flights = new List<Flight>();
    private string name = string.Empty;
    private string iataCode = string.Empty;
    private string city = string.Empty;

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

    public string IataCode
    {
        get => iataCode;
        set
        {
            if (value is null || !IataRegex.IsMatch(value))
                throw new FormatException("Код IATA: рівно 3 великі латинські літери.");
            iataCode = value;
        }
    }

    public string City
    {
        get => city;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Місто не може бути порожнім.", nameof(City));
            city = value;
        }
    }

    public IReadOnlyList<Terminal> Terminals => terminals;

    public IReadOnlyList<Flight> Flights => flights;

    public Airport(string name, string iataCode, string city)
    {
        Name = name;
        IataCode = iataCode;
        City = city;
    }

    public Terminal AddTerminal(string name)
    {
        Terminal terminal = new Terminal(name);
        if (terminals.Any(t => string.Equals(t.Name, terminal.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Термінал з такою назвою уже існує.");
        terminals.Add(terminal);
        return terminal;
    }

    public void AddFlight(Flight flight)
    {
        if (flight is null)
            throw new ArgumentNullException(nameof(flight));
        if (flight.Origin.IataCode != IataCode && flight.Destination.IataCode != IataCode)
            throw new InvalidOperationException("Рейс не пов'язаний з цим аеропортом.");
        if (flights.Any(f => f.Number == flight.Number))
            throw new InvalidOperationException("Рейс з таким номером уже доданий.");
        flights.Add(flight);
    }

    public Flight? FindFlight(string flightNumber)
    {
        return flights.Find(f => f.Number == flightNumber);
    }

    public List<Flight> GetDepartures()
    {
        return flights.Where(f => f.Origin.IataCode == IataCode).OrderBy(f => f.DepartureTime).ToList();
    }

    public List<Flight> GetArrivals()
    {
        return flights.Where(f => f.Destination.IataCode == IataCode).OrderBy(f => f.ArrivalTime).ToList();
    }

    public int GetTotalGateCount()
    {
        return terminals.Sum(t => t.GetGateCount());
    }

    public List<Flight> FindFlights(Predicate<Flight> match)
    {
        if (match is null)
            throw new ArgumentNullException(nameof(match));
        return flights.FindAll(match);
    }

    public List<Flight> SortFlights<TKey>(Func<Flight, TKey> keySelector)
    {
        if (keySelector is null)
            throw new ArgumentNullException(nameof(keySelector));
        return flights.OrderBy(keySelector).ToList();
    }
}

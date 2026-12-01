using System.Text.RegularExpressions;

public class Flight : IBookable, IPrintable, IComparable<Flight>
{
    private static readonly Regex NumberRegex = new Regex(@"^[A-Z]{2}\d{1,4}$");
    private readonly List<CrewMember> crew = new List<CrewMember>();
    private readonly List<Ticket> tickets = new List<Ticket>();
    private decimal basePrice = 1000m;
    private PriceCalculator priceCalculator = DefaultPriceCalculator;

    public string Number { get; }

    public Aircraft Aircraft { get; }

    public Airport Origin { get; }

    public Airport Destination { get; }

    public DateTime DepartureTime { get; }

    public DateTime ArrivalTime { get; }

    public FlightStatus Status { get; private set; }

    public event FlightStatusChangedHandler? StatusChanged;

    public event EventHandler<TicketEventArgs>? TicketBooked;

    public event EventHandler<TicketEventArgs>? TicketCancelled;

    public PriceCalculator PriceCalculator
    {
        get => priceCalculator;
        set
        {
            if (value is null)
                throw new ArgumentNullException(nameof(PriceCalculator));
            priceCalculator = value;
        }
    }

    public decimal BasePrice
    {
        get => basePrice;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(BasePrice), "Ціна має бути більшою за 0.");
            basePrice = value;
        }
    }

    public IReadOnlyList<CrewMember> Crew => crew;

    public IReadOnlyList<Ticket> Tickets => tickets;

    public Flight(string number, Aircraft aircraft, Airport origin, Airport destination,
                  DateTime departureTime, DateTime arrivalTime)
    {
        if (number is null || !NumberRegex.IsMatch(number))
            throw new FormatException("Номер рейсу: 2 великі літери та 1-4 цифри.");
        if (aircraft is null)
            throw new ArgumentNullException(nameof(aircraft));
        if (origin is null)
            throw new ArgumentNullException(nameof(origin));
        if (destination is null)
            throw new ArgumentNullException(nameof(destination));
        if (origin.IataCode == destination.IataCode)
            throw new ArgumentException("Пункти відправлення і призначення збігаються.");
        if (arrivalTime <= departureTime)
            throw new ArgumentException("Час прибуття має бути пізніше за час відправлення.", nameof(arrivalTime));

        Number = number;
        Aircraft = aircraft;
        Origin = origin;
        Destination = destination;
        DepartureTime = departureTime;
        ArrivalTime = arrivalTime;
        Status = FlightStatus.Scheduled;
    }

    public void AddCrewMember(CrewMember member)
    {
        if (member is null)
            throw new ArgumentNullException(nameof(member));
        if (crew.Any(c => c.LicenseNumber == member.LicenseNumber))
            throw new InvalidOperationException("Член екіпажу з таким номером ліцензії уже доданий.");
        crew.Add(member);
    }

    public bool HasCaptain()
    {
        return crew.Any(c => c.Role == CrewRole.Captain);
    }

    public TimeSpan GetDuration()
    {
        return ArrivalTime - DepartureTime;
    }

    public void ChangeStatus(FlightStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
            throw new ArgumentOutOfRangeException(nameof(newStatus), "Невідомий статус рейсу.");
        if (Status == FlightStatus.Arrived || Status == FlightStatus.Cancelled)
            throw new InvalidOperationException("Статус завершеного або скасованого рейсу змінити не можна.");
        FlightStatus oldStatus = Status;
        Status = newStatus;
        StatusChanged?.Invoke(this, oldStatus, newStatus);
    }

    public Ticket Book(Passenger passenger, SeatClass seatClass)
    {
        if (passenger is null)
            throw new ArgumentNullException(nameof(passenger));
        if (Status == FlightStatus.Departed || Status == FlightStatus.Arrived || Status == FlightStatus.Cancelled)
            throw new InvalidOperationException("Бронювання на цей рейс недоступне.");
        if (tickets.Count >= Aircraft.Capacity)
            throw new InvalidOperationException("Вільних місць немає.");
        if (tickets.Any(t => ReferenceEquals(t.Passenger, passenger)))
            throw new InvalidOperationException("Пасажир уже має квиток на цей рейс.");

        int seat = 1;
        while (tickets.Any(t => t.SeatNumber == seat))
            seat++;

        decimal price = PriceCalculator(BasePrice, seatClass);

        Ticket ticket = new Ticket($"{Number}-{seat:D3}", Number, passenger, seatClass, seat, price);
        tickets.Add(ticket);
        passenger.AddTicket(ticket);
        TicketBooked?.Invoke(this, new TicketEventArgs(ticket));
        return ticket;
    }

    public static decimal DefaultPriceCalculator(decimal basePrice, SeatClass seatClass)
    {
        decimal coefficient = seatClass switch
        {
            SeatClass.Business => 2.5m,
            SeatClass.First => 4m,
            _ => 1m
        };
        return basePrice * coefficient;
    }

    public bool CancelBooking(string ticketNumber)
    {
        if (Status == FlightStatus.Departed || Status == FlightStatus.Arrived)
            throw new InvalidOperationException("Скасування бронювання для цього рейсу недоступне.");
        Ticket? ticket = tickets.Find(t => t.Number == ticketNumber);
        if (ticket is null)
            return false;
        tickets.Remove(ticket);
        ticket.Passenger.RemoveTicket(ticketNumber);
        TicketCancelled?.Invoke(this, new TicketEventArgs(ticket));
        return true;
    }

    public void ForEachTicket(Action<Ticket> action)
    {
        if (action is null)
            throw new ArgumentNullException(nameof(action));
        foreach (Ticket ticket in tickets.ToList())
            action(ticket);
    }

    public List<Ticket> GetTicketsWhere(Predicate<Ticket> match)
    {
        if (match is null)
            throw new ArgumentNullException(nameof(match));
        return tickets.FindAll(match);
    }

    public int GetAvailableSeats()
    {
        return Aircraft.Capacity - tickets.Count;
    }

    public void PrintToDisplay()
    {
        Console.WriteLine($"Рейс {Number}: {Origin.IataCode} -> {Destination.IataCode}, " +
                          $"відправлення {DepartureTime:dd.MM.yyyy HH:mm}, статус {Status}");
    }

    public int CompareTo(Flight? other)
    {
        if (other is null)
            return 1;
        return DepartureTime.CompareTo(other.DepartureTime);
    }
}

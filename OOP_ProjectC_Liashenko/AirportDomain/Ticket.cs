public class Ticket : IPrintable, IComparable<Ticket>
{

    public string Number { get; }

    public string FlightNumber { get; }

    public Passenger Passenger { get; }

    public SeatClass SeatClass { get; }

    public int SeatNumber { get; }

    public decimal Price { get; }

    public Ticket(string number, string flightNumber, Passenger passenger, SeatClass seatClass, int seatNumber, decimal price)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Номер квитка не може бути порожнім.", nameof(number));
        if (passenger is null)
            throw new ArgumentNullException(nameof(passenger));
        if (seatNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(seatNumber), "Номер місця не може бути менше 1.");
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Ціна має бути більшою за 0.");

        Number = number;
        FlightNumber = flightNumber;
        Passenger = passenger;
        SeatClass = seatClass;
        SeatNumber = seatNumber;
        Price = price;
    }

    public void PrintToDisplay()
    {
        Console.WriteLine($"Квиток {Number}: {Passenger.GetFullName()}, місце {SeatNumber} ({SeatClass}), ціна {Price:0.##}");
    }

    public int CompareTo(Ticket? other)
    {
        if (other is null)
            return 1;
        return SeatNumber.CompareTo(other.SeatNumber);
    }
}

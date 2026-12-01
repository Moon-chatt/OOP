public class Flight : IBookable, IPrintable
{

    public string Number
    {
        get => throw new NotImplementedException();
    }

    public Aircraft Aircraft
    {
        get => throw new NotImplementedException();
    }

    public Airport Origin
    {
        get => throw new NotImplementedException();
    }

    public Airport Destination
    {
        get => throw new NotImplementedException();
    }

    public DateTime DepartureTime
    {
        get => throw new NotImplementedException();
    }

    public DateTime ArrivalTime
    {
        get => throw new NotImplementedException();
    }

    public FlightStatus Status
    {
        get => throw new NotImplementedException();
    }

    public decimal BasePrice
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public IReadOnlyList<CrewMember> Crew
    {
        get => throw new NotImplementedException();
    }

    public IReadOnlyList<Ticket> Tickets
    {
        get => throw new NotImplementedException();
    }

    public Flight(string number, Aircraft aircraft, Airport origin, Airport destination,
                  DateTime departureTime, DateTime arrivalTime)
    {
        throw new NotImplementedException();
    }

    public void AddCrewMember(CrewMember member)
    {
        throw new NotImplementedException();
    }

    public bool HasCaptain()
    {
        throw new NotImplementedException();
    }

    public TimeSpan GetDuration()
    {
        throw new NotImplementedException();
    }

    public void ChangeStatus(FlightStatus newStatus)
    {
        throw new NotImplementedException();
    }

    public Ticket Book(Passenger passenger, SeatClass seatClass)
    {
        throw new NotImplementedException();
    }

    public bool CancelBooking(string ticketNumber)
    {
        throw new NotImplementedException();
    }

    public int GetAvailableSeats()
    {
        throw new NotImplementedException();
    }

    public void PrintToDisplay()
    {
        throw new NotImplementedException();
    }
}

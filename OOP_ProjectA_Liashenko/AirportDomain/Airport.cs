public class Airport
{

    public string Name
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public string IataCode
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public string City
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public IReadOnlyList<Terminal> Terminals
    {
        get => throw new NotImplementedException();
    }

    public IReadOnlyList<Flight> Flights
    {
        get => throw new NotImplementedException();
    }

    public Airport(string name, string iataCode, string city)
    {
        throw new NotImplementedException();
    }

    public Terminal AddTerminal(string name)
    {
        throw new NotImplementedException();
    }

    public void AddFlight(Flight flight)
    {
        throw new NotImplementedException();
    }

    public Flight? FindFlight(string flightNumber)
    {
        throw new NotImplementedException();
    }

    public List<Flight> GetDepartures()
    {
        throw new NotImplementedException();
    }

    public List<Flight> GetArrivals()
    {
        throw new NotImplementedException();
    }

    public int GetTotalGateCount()
    {
        throw new NotImplementedException();
    }
}

public class Ticket : IPrintable
{

    public string Number
    {
        get => throw new NotImplementedException();
    }

    public string FlightNumber
    {
        get => throw new NotImplementedException();
    }

    public Passenger Passenger
    {
        get => throw new NotImplementedException();
    }

    public SeatClass SeatClass
    {
        get => throw new NotImplementedException();
    }

    public int SeatNumber
    {
        get => throw new NotImplementedException();
    }

    public decimal Price
    {
        get => throw new NotImplementedException();
    }

    public Ticket(string number, string flightNumber, Passenger passenger, SeatClass seatClass, int seatNumber, decimal price)
    {
        throw new NotImplementedException();
    }

    public void PrintToDisplay()
    {
        throw new NotImplementedException();
    }
}

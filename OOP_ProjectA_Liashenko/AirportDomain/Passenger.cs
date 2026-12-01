public class Passenger : IPerson
{
    public string FirstName
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public string LastName
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public DateTime BirthDate
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public string PassportNumber
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public IReadOnlyList<Ticket> Tickets
    {
        get => throw new NotImplementedException();
    }

    public Passenger(string firstName, string lastName, DateTime birthDate, string passportNumber)
    {
        throw new NotImplementedException();
    }

    public string GetFullName()
    {
        throw new NotImplementedException();
    }

    public int GetAge()
    {
        throw new NotImplementedException();
    }

    public void AddTicket(Ticket ticket)
    {
        throw new NotImplementedException();
    }

    public bool RemoveTicket(string ticketNumber)
    {
        throw new NotImplementedException();
    }

    public decimal GetTotalSpent()
    {
        throw new NotImplementedException();
    }
}

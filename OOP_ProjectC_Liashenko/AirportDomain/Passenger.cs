using System.Text.RegularExpressions;

public class Passenger : Person
{
    private static readonly Regex PassportRegex = new Regex(@"^[A-Z]{2}\d{6}$");
    private readonly List<Ticket> tickets = new List<Ticket>();
    private string passportNumber = string.Empty;

    public string PassportNumber
    {
        get => passportNumber;
        set
        {
            if (value is null || !PassportRegex.IsMatch(value))
                throw new FormatException("Номер паспорта має формат: 2 великі літери та 6 цифр.");
            passportNumber = value;
        }
    }

    public IReadOnlyList<Ticket> Tickets => tickets;

    public override string Category => "Пасажир";
    public override int MinAge => 0;

    public Passenger(string firstName, string lastName, DateTime birthDate, string passportNumber)
        : base(firstName, lastName, birthDate)
    {
        PassportNumber = passportNumber;
    }

    public void AddTicket(Ticket ticket)
    {
        if (ticket is null)
            throw new ArgumentNullException(nameof(ticket));
        tickets.Add(ticket);
    }

    public bool RemoveTicket(string ticketNumber)
    {
        Ticket? ticket = tickets.Find(t => t.Number == ticketNumber);
        return ticket is not null && tickets.Remove(ticket);
    }

    public decimal GetTotalSpent()
    {
        return tickets.Sum(t => t.Price);
    }

    public override void PrintToDisplay()
    {
        base.PrintToDisplay();
        Console.WriteLine($"  Паспорт: {PassportNumber}, квитків: {tickets.Count}, витрачено: {GetTotalSpent():0.##}");
    }
}

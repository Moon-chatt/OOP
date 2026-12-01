[TestClass]
public class PassengerTest
{
    private Passenger passenger = null!;

    [TestInitialize]
    public void Setup()
    {
        passenger = new Passenger("Іван", "Петренко", new DateTime(1995, 5, 20), "AB123456");
    }

    private Ticket CreateTicket(string number, decimal price)
    {
        return new Ticket(number, "PS101", passenger, SeatClass.Economy, 1, price);
    }

    [TestMethod]
    public void ConstructorTest_valid_values_are_set_and_tickets_are_empty()
    {
        Assert.AreEqual("Іван", passenger.FirstName);
        Assert.AreEqual("Петренко", passenger.LastName);
        Assert.AreEqual(new DateTime(1995, 5, 20), passenger.BirthDate);
        Assert.AreEqual("AB123456", passenger.PassportNumber);
        Assert.AreEqual(0, passenger.Tickets.Count);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_first_name_throws_ArgumentException(string firstName)
    {
        Assert.Throws<ArgumentException>(
            () => new Passenger(firstName, "Петренко", new DateTime(1995, 5, 20), "AB123456"));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_last_name_throws_ArgumentException(string lastName)
    {
        Assert.Throws<ArgumentException>(
            () => new Passenger("Іван", lastName, new DateTime(1995, 5, 20), "AB123456"));
    }

    [TestMethod]
    public void ConstructorTest_null_first_name_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Passenger(null!, "Петренко", new DateTime(1995, 5, 20), "AB123456"));
    }

    [TestMethod]
    public void ConstructorTest_future_birth_date_throws_ArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Passenger("Іван", "Петренко", DateTime.Today.AddDays(1), "AB123456"));
    }

    [TestMethod]
    [DataRow("AB12345")]
    [DataRow("ab123456")]
    [DataRow("A1234567")]
    [DataRow("AB1234567")]
    [DataRow("123456AB")]
    [DataRow("")]
    public void ConstructorTest_incorrect_passport_number_throws_FormatException(string passport)
    {
        Assert.Throws<FormatException>(
            () => new Passenger("Іван", "Петренко", new DateTime(1995, 5, 20), passport));
    }

    [TestMethod]
    public void FirstNameSetter_empty_value_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => passenger.FirstName = "");
    }

    [TestMethod]
    public void LastNameSetter_valid_value_changes_last_name()
    {
        passenger.LastName = "Мельник";

        Assert.AreEqual("Мельник", passenger.LastName);
    }

    [TestMethod]
    public void BirthDateSetter_future_date_throws_ArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => passenger.BirthDate = DateTime.Today.AddDays(1));
    }

    [TestMethod]
    public void PassportNumberSetter_incorrect_value_throws_FormatException()
    {
        Assert.Throws<FormatException>(() => passenger.PassportNumber = "12");
    }

    [TestMethod]
    public void GetFullNameTest_returns_last_name_then_first_name()
    {
        Assert.AreEqual("Петренко Іван", passenger.GetFullName());
    }

    [TestMethod]
    public void GetAgeTest_birthday_today_returns_full_years()
    {
        Passenger p = new Passenger("Іван", "Петренко", DateTime.Today.AddYears(-30), "AB123456");

        Assert.AreEqual(30, p.GetAge());
    }

    [TestMethod]
    public void GetAgeTest_birthday_tomorrow_returns_one_year_less()
    {
        Passenger p = new Passenger("Іван", "Петренко", DateTime.Today.AddYears(-30).AddDays(1), "AB123456");

        Assert.AreEqual(29, p.GetAge());
    }

    [TestMethod]
    public void AddTicketTest_ticket_is_added_to_Tickets()
    {
        Ticket ticket = CreateTicket("PS101-001", 1000m);

        passenger.AddTicket(ticket);

        Assert.AreEqual(1, passenger.Tickets.Count);
        Assert.AreSame(ticket, passenger.Tickets[0]);
    }

    [TestMethod]
    public void AddTicketTest_null_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => passenger.AddTicket(null!));
    }

    [TestMethod]
    public void RemoveTicketTest_existing_ticket_returns_true_and_is_removed()
    {
        passenger.AddTicket(CreateTicket("PS101-001", 1000m));

        bool removed = passenger.RemoveTicket("PS101-001");

        Assert.IsTrue(removed);
        Assert.AreEqual(0, passenger.Tickets.Count);
    }

    [TestMethod]
    public void RemoveTicketTest_unknown_ticket_returns_false()
    {
        passenger.AddTicket(CreateTicket("PS101-001", 1000m));

        Assert.IsFalse(passenger.RemoveTicket("PS999-001"));
        Assert.AreEqual(1, passenger.Tickets.Count);
    }

    [TestMethod]
    public void GetTotalSpentTest_returns_sum_of_ticket_prices()
    {
        passenger.AddTicket(CreateTicket("PS101-001", 1000m));
        passenger.AddTicket(CreateTicket("PS102-001", 2500m));

        Assert.AreEqual(3500m, passenger.GetTotalSpent());
    }

    [TestMethod]
    public void GetTotalSpentTest_no_tickets_returns_0()
    {
        Assert.AreEqual(0m, passenger.GetTotalSpent());
    }
}

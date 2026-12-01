[DoNotParallelize]
[TestClass]
public class TicketTest
{
    private Passenger passenger = null!;

    [TestInitialize]
    public void Setup()
    {
        passenger = TestData.CreatePassenger();
    }

    [TestMethod]
    public void ConstructorTest_valid_values_are_set()
    {
        Ticket ticket = new Ticket("PS101-001", "PS101", passenger, SeatClass.Business, 1, 2500m);

        Assert.AreEqual("PS101-001", ticket.Number);
        Assert.AreEqual("PS101", ticket.FlightNumber);
        Assert.AreSame(passenger, ticket.Passenger);
        Assert.AreEqual(SeatClass.Business, ticket.SeatClass);
        Assert.AreEqual(1, ticket.SeatNumber);
        Assert.AreEqual(2500m, ticket.Price);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_number_throws_ArgumentException(string number)
    {
        Assert.Throws<ArgumentException>(
            () => new Ticket(number, "PS101", passenger, SeatClass.Economy, 1, 1000m));
    }

    [TestMethod]
    public void ConstructorTest_null_number_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Ticket(null!, "PS101", passenger, SeatClass.Economy, 1, 1000m));
    }

    [TestMethod]
    public void ConstructorTest_null_passenger_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new Ticket("PS101-001", "PS101", null!, SeatClass.Economy, 1, 1000m));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void ConstructorTest_seat_number_less_than_1_throws_ArgumentOutOfRangeException(int seat)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Ticket("PS101-001", "PS101", passenger, SeatClass.Economy, seat, 1000m));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-50)]
    public void ConstructorTest_not_positive_price_throws_ArgumentOutOfRangeException(int price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Ticket("PS101-001", "PS101", passenger, SeatClass.Economy, 1, price));
    }

    [TestMethod]
    public void PrintToDisplayTest_writes_number_passenger_name_seat_and_price()
    {
        Ticket ticket = new Ticket("PS101-007", "PS101", passenger, SeatClass.Economy, 7, 1000m);

        string output = TestData.CaptureConsole(() => ticket.PrintToDisplay());

        Assert.IsTrue(output.Contains("PS101-007"));
        Assert.IsTrue(output.Contains("Петренко"));
        Assert.IsTrue(output.Contains("7"));
        Assert.IsTrue(output.Contains("1000"));
    }
}

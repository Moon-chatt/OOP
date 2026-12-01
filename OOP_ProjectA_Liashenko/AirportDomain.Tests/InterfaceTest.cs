[DoNotParallelize]
[TestClass]
public class InterfaceTest
{
    [TestMethod]
    public void IPersonTest_passenger_and_crew_member_return_full_names_through_interface()
    {
        List<IPerson> people = new List<IPerson>
        {
            TestData.CreatePassenger(),
            TestData.CreateCrewMember()
        };

        Assert.AreEqual("Петренко Іван", people[0].GetFullName());
        Assert.AreEqual("Коваленко Олег", people[1].GetFullName());
    }

    [TestMethod]
    public void IPersonTest_properties_can_be_changed_through_interface()
    {
        IPerson person = TestData.CreatePassenger();

        person.FirstName = "Марія";
        person.LastName = "Мельник";

        Assert.AreEqual("Мельник Марія", person.GetFullName());
    }

    [TestMethod]
    public void IBookableTest_flight_books_and_counts_seats_through_interface()
    {
        IBookable bookable = TestData.CreateFlight("PS101", 20);

        Ticket ticket = bookable.Book(TestData.CreatePassenger(), SeatClass.Economy);

        Assert.AreEqual(19, bookable.GetAvailableSeats());
        Assert.IsTrue(bookable.CancelBooking(ticket.Number));
        Assert.AreEqual(20, bookable.GetAvailableSeats());
    }

    [TestMethod]
    public void IPrintableTest_ticket_and_flight_print_through_interface()
    {
        Flight flight = TestData.CreateFlight("PS101", 20);
        Ticket ticket = flight.Book(TestData.CreatePassenger(), SeatClass.Economy);
        List<IPrintable> printables = new List<IPrintable> { flight, ticket };

        string output = TestData.CaptureConsole(() =>
        {
            foreach (IPrintable item in printables)
                item.PrintToDisplay();
        });

        Assert.IsTrue(output.Contains("PS101-001"));
        Assert.IsTrue(output.Contains("HRK"));
    }
}

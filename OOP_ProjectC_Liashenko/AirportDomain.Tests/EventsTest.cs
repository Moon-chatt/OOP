[TestClass]
public class EventsTest
{
    private Flight flight = null!;

    [TestInitialize]
    public void Setup()
    {
        flight = TestData.CreateFlight("PS101", 10);
    }

    [TestMethod]
    public void StatusChangedTest_event_is_raised_with_old_and_new_status()
    {
        FlightStatus? oldValue = null;
        FlightStatus? newValue = null;
        Flight? sender = null;
        flight.StatusChanged += (f, oldStatus, newStatus) =>
        {
            sender = f;
            oldValue = oldStatus;
            newValue = newStatus;
        };

        flight.ChangeStatus(FlightStatus.Boarding);

        Assert.AreSame(flight, sender);
        Assert.AreEqual(FlightStatus.Scheduled, oldValue);
        Assert.AreEqual(FlightStatus.Boarding, newValue);
    }

    [TestMethod]
    public void StatusChangedTest_handler_sees_already_updated_Status()
    {
        FlightStatus statusInsideHandler = FlightStatus.Scheduled;
        flight.StatusChanged += (f, oldStatus, newStatus) => statusInsideHandler = f.Status;

        flight.ChangeStatus(FlightStatus.Delayed);

        Assert.AreEqual(FlightStatus.Delayed, statusInsideHandler);
    }

    [TestMethod]
    public void StatusChangedTest_event_is_raised_for_every_change()
    {
        int calls = 0;
        flight.StatusChanged += (f, oldStatus, newStatus) => calls++;

        flight.ChangeStatus(FlightStatus.Boarding);
        flight.ChangeStatus(FlightStatus.Departed);
        flight.ChangeStatus(FlightStatus.Arrived);

        Assert.AreEqual(3, calls);
    }

    [TestMethod]
    public void StatusChangedTest_multicast_all_subscribers_are_called()
    {
        int first = 0;
        int second = 0;
        flight.StatusChanged += (f, o, n) => first++;
        flight.StatusChanged += (f, o, n) => second++;

        flight.ChangeStatus(FlightStatus.Boarding);

        Assert.AreEqual(1, first);
        Assert.AreEqual(1, second);
    }

    [TestMethod]
    public void StatusChangedTest_method_group_can_be_subscribed()
    {
        statusCalls = 0;
        flight.StatusChanged += CountStatusChange;

        flight.ChangeStatus(FlightStatus.Boarding);

        Assert.AreEqual(1, statusCalls);
    }

    private int statusCalls;

    private void CountStatusChange(Flight f, FlightStatus oldStatus, FlightStatus newStatus)
    {
        statusCalls++;
    }

    [TestMethod]
    public void StatusChangedTest_unsubscribed_handler_is_not_called()
    {
        int calls = 0;
        FlightStatusChangedHandler handler = (f, o, n) => calls++;
        flight.StatusChanged += handler;
        flight.ChangeStatus(FlightStatus.Boarding);

        flight.StatusChanged -= handler;
        flight.ChangeStatus(FlightStatus.Departed);

        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    public void StatusChangedTest_no_subscribers_does_not_throw()
    {
        flight.ChangeStatus(FlightStatus.Boarding);

        Assert.AreEqual(FlightStatus.Boarding, flight.Status);
    }

    [TestMethod]
    public void StatusChangedTest_not_raised_when_change_is_forbidden()
    {
        flight.ChangeStatus(FlightStatus.Arrived);
        int calls = 0;
        flight.StatusChanged += (f, o, n) => calls++;

        Assert.Throws<InvalidOperationException>(() => flight.ChangeStatus(FlightStatus.Boarding));

        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void StatusChangedTest_not_raised_for_undefined_status()
    {
        int calls = 0;
        flight.StatusChanged += (f, o, n) => calls++;

        Assert.Throws<ArgumentOutOfRangeException>(() => flight.ChangeStatus((FlightStatus)99));

        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void TicketBookedTest_event_is_raised_with_ticket_and_sender()
    {
        object? sender = null;
        Ticket? received = null;
        flight.TicketBooked += (s, e) =>
        {
            sender = s;
            received = e.Ticket;
        };

        Ticket ticket = flight.Book(TestData.CreatePassenger(), SeatClass.Business);

        Assert.AreSame(flight, sender);
        Assert.AreSame(ticket, received);
    }

    [TestMethod]
    public void TicketBookedTest_ticket_is_already_in_flight_when_event_is_raised()
    {
        bool contained = false;
        flight.TicketBooked += (s, e) => contained = flight.Tickets.Contains(e.Ticket);

        flight.Book(TestData.CreatePassenger(), SeatClass.Economy);

        Assert.IsTrue(contained);
    }

    [TestMethod]
    public void TicketBookedTest_raised_once_per_booking()
    {
        int calls = 0;
        flight.TicketBooked += (s, e) => calls++;

        flight.Book(TestData.CreatePassenger("AB000001"), SeatClass.Economy);
        flight.Book(TestData.CreatePassenger("AB000002"), SeatClass.Economy);

        Assert.AreEqual(2, calls);
    }

    [TestMethod]
    public void TicketBookedTest_not_raised_when_booking_fails()
    {
        Passenger passenger = TestData.CreatePassenger();
        flight.Book(passenger, SeatClass.Economy);
        int calls = 0;
        flight.TicketBooked += (s, e) => calls++;

        Assert.Throws<InvalidOperationException>(() => flight.Book(passenger, SeatClass.Economy));

        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void TicketBookedTest_not_raised_when_flight_is_departed()
    {
        flight.ChangeStatus(FlightStatus.Departed);
        int calls = 0;
        flight.TicketBooked += (s, e) => calls++;

        Assert.Throws<InvalidOperationException>(() => flight.Book(TestData.CreatePassenger(), SeatClass.Economy));

        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void TicketBookedTest_unsubscribed_handler_is_not_called()
    {
        int calls = 0;
        EventHandler<TicketEventArgs> handler = (s, e) => calls++;
        flight.TicketBooked += handler;
        flight.TicketBooked -= handler;

        flight.Book(TestData.CreatePassenger(), SeatClass.Economy);

        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void TicketCancelledTest_event_is_raised_with_cancelled_ticket()
    {
        Ticket ticket = flight.Book(TestData.CreatePassenger(), SeatClass.Economy);
        Ticket? received = null;
        object? sender = null;
        flight.TicketCancelled += (s, e) =>
        {
            sender = s;
            received = e.Ticket;
        };

        bool result = flight.CancelBooking(ticket.Number);

        Assert.IsTrue(result);
        Assert.AreSame(flight, sender);
        Assert.AreSame(ticket, received);
    }

    [TestMethod]
    public void TicketCancelledTest_ticket_is_already_removed_when_event_is_raised()
    {
        Ticket ticket = flight.Book(TestData.CreatePassenger(), SeatClass.Economy);
        bool stillThere = true;
        flight.TicketCancelled += (s, e) => stillThere = flight.Tickets.Contains(e.Ticket);

        flight.CancelBooking(ticket.Number);

        Assert.IsFalse(stillThere);
    }

    [TestMethod]
    public void TicketCancelledTest_not_raised_for_unknown_ticket()
    {
        int calls = 0;
        flight.TicketCancelled += (s, e) => calls++;

        bool result = flight.CancelBooking("PS101-999");

        Assert.IsFalse(result);
        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void TicketCancelledTest_booking_and_cancelling_events_are_independent()
    {
        int booked = 0;
        int cancelled = 0;
        flight.TicketBooked += (s, e) => booked++;
        flight.TicketCancelled += (s, e) => cancelled++;

        Ticket ticket = flight.Book(TestData.CreatePassenger(), SeatClass.Economy);
        flight.CancelBooking(ticket.Number);

        Assert.AreEqual(1, booked);
        Assert.AreEqual(1, cancelled);
    }

    [TestMethod]
    public void TicketEventArgsTest_stores_ticket()
    {
        Ticket ticket = flight.Book(TestData.CreatePassenger(), SeatClass.Economy);

        TicketEventArgs args = new TicketEventArgs(ticket);

        Assert.AreSame(ticket, args.Ticket);
    }

    [TestMethod]
    public void TicketEventArgsTest_is_EventArgs()
    {
        Ticket ticket = flight.Book(TestData.CreatePassenger(), SeatClass.Economy);

        EventArgs args = new TicketEventArgs(ticket);

        Assert.IsTrue(args is TicketEventArgs);
    }

    [TestMethod]
    public void TicketEventArgsTest_null_ticket_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new TicketEventArgs(null!));
    }

    [TestMethod]
    public void EventsTest_two_flights_have_independent_subscribers()
    {
        Flight other = TestData.CreateFlight("PS102", 10);
        int calls = 0;
        flight.StatusChanged += (f, o, n) => calls++;

        other.ChangeStatus(FlightStatus.Boarding);

        Assert.AreEqual(0, calls);
    }
}

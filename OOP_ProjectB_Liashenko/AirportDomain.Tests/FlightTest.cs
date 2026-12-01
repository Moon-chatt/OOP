[DoNotParallelize]
[TestClass]
public class FlightTest
{
    private Airport origin = null!;
    private Airport destination = null!;
    private Aircraft aircraft = null!;
    private Flight flight = null!;
    private DateTime departure;
    private DateTime arrival;

    [TestInitialize]
    public void Setup()
    {
        departure = new DateTime(2027, 1, 15, 10, 0, 0);
        arrival = departure.AddMinutes(90);
        origin = new Airport("Kharkiv International", "HRK", "Харків");
        destination = new Airport("Boryspil International", "KBP", "Київ");
        aircraft = new Aircraft("Boeing 737-800", "UR-PSA", 10);
        flight = new Flight("PS101", aircraft, origin, destination, departure, arrival);
    }

    private Passenger NewPassenger(int index)
    {
        return TestData.CreatePassenger("AB" + index.ToString("000000"));
    }

    [TestMethod]
    public void ConstructorTest_valid_values_are_set()
    {
        Assert.AreEqual("PS101", flight.Number);
        Assert.AreSame(aircraft, flight.Aircraft);
        Assert.AreSame(origin, flight.Origin);
        Assert.AreSame(destination, flight.Destination);
        Assert.AreEqual(departure, flight.DepartureTime);
        Assert.AreEqual(arrival, flight.ArrivalTime);
    }

    [TestMethod]
    public void ConstructorTest_default_status_is_Scheduled_and_base_price_is_1000()
    {
        Assert.AreEqual(FlightStatus.Scheduled, flight.Status);
        Assert.AreEqual(1000m, flight.BasePrice);
    }

    [TestMethod]
    public void ConstructorTest_crew_and_tickets_are_empty()
    {
        Assert.AreEqual(0, flight.Crew.Count);
        Assert.AreEqual(0, flight.Tickets.Count);
    }

    [TestMethod]
    [DataRow("P")]
    [DataRow("101")]
    [DataRow("ps101")]
    [DataRow("PS")]
    [DataRow("PS12345")]
    [DataRow("PS-101")]
    public void ConstructorTest_incorrect_number_throws_FormatException(string number)
    {
        Assert.Throws<FormatException>(
            () => new Flight(number, aircraft, origin, destination, departure, arrival));
    }

    [TestMethod]
    public void ConstructorTest_null_aircraft_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new Flight("PS101", null!, origin, destination, departure, arrival));
    }

    [TestMethod]
    public void ConstructorTest_null_origin_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new Flight("PS101", aircraft, null!, destination, departure, arrival));
    }

    [TestMethod]
    public void ConstructorTest_null_destination_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new Flight("PS101", aircraft, origin, null!, departure, arrival));
    }

    [TestMethod]
    public void ConstructorTest_same_origin_and_destination_throws_ArgumentException()
    {
        Airport sameCode = new Airport("Another Name", "HRK", "Харків");

        Assert.Throws<ArgumentException>(
            () => new Flight("PS101", aircraft, origin, sameCode, departure, arrival));
    }

    [TestMethod]
    public void ConstructorTest_arrival_before_departure_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Flight("PS101", aircraft, origin, destination, departure, departure.AddMinutes(-1)));
    }

    [TestMethod]
    public void ConstructorTest_arrival_equal_to_departure_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Flight("PS101", aircraft, origin, destination, departure, departure));
    }

    [TestMethod]
    public void BasePriceSetter_valid_value_changes_price()
    {
        flight.BasePrice = 1500m;

        Assert.AreEqual(1500m, flight.BasePrice);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-100)]
    public void BasePriceSetter_not_positive_value_throws_ArgumentOutOfRangeException(int price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => flight.BasePrice = price);
    }

    [TestMethod]
    public void AddCrewMemberTest_member_is_added_to_Crew()
    {
        CrewMember member = TestData.CreateCrewMember(CrewRole.Captain, "KH1234");

        flight.AddCrewMember(member);

        Assert.AreEqual(1, flight.Crew.Count);
        Assert.AreSame(member, flight.Crew[0]);
    }

    [TestMethod]
    public void AddCrewMemberTest_null_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => flight.AddCrewMember(null!));
    }

    [TestMethod]
    public void AddCrewMemberTest_duplicate_license_number_throws_InvalidOperationException()
    {
        flight.AddCrewMember(TestData.CreateCrewMember(CrewRole.Captain, "KH1234"));

        Assert.Throws<InvalidOperationException>(
            () => flight.AddCrewMember(TestData.CreateCrewMember(CrewRole.FirstOfficer, "KH1234")));
    }

    [TestMethod]
    public void HasCaptainTest_crew_with_captain_returns_true()
    {
        flight.AddCrewMember(TestData.CreateCrewMember(CrewRole.FlightAttendant, "KH1111"));
        flight.AddCrewMember(TestData.CreateCrewMember(CrewRole.Captain, "KH2222"));

        Assert.IsTrue(flight.HasCaptain());
    }

    [TestMethod]
    public void HasCaptainTest_crew_without_captain_returns_false()
    {
        flight.AddCrewMember(TestData.CreateCrewMember(CrewRole.FlightAttendant, "KH1111"));

        Assert.IsFalse(flight.HasCaptain());
    }

    [TestMethod]
    public void HasCaptainTest_empty_crew_returns_false()
    {
        Assert.IsFalse(flight.HasCaptain());
    }

    [TestMethod]
    public void GetDurationTest_returns_difference_between_arrival_and_departure()
    {
        Assert.AreEqual(TimeSpan.FromMinutes(90), flight.GetDuration());
    }

    [TestMethod]
    public void ChangeStatusTest_scheduled_to_boarding_changes_status()
    {
        flight.ChangeStatus(FlightStatus.Boarding);

        Assert.AreEqual(FlightStatus.Boarding, flight.Status);
    }

    [TestMethod]
    public void ChangeStatusTest_delayed_flight_can_be_changed_again()
    {
        flight.ChangeStatus(FlightStatus.Delayed);

        flight.ChangeStatus(FlightStatus.Departed);

        Assert.AreEqual(FlightStatus.Departed, flight.Status);
    }

    [TestMethod]
    public void ChangeStatusTest_from_Arrived_throws_InvalidOperationException()
    {
        flight.ChangeStatus(FlightStatus.Arrived);

        Assert.Throws<InvalidOperationException>(() => flight.ChangeStatus(FlightStatus.Delayed));
    }

    [TestMethod]
    public void ChangeStatusTest_from_Cancelled_throws_InvalidOperationException()
    {
        flight.ChangeStatus(FlightStatus.Cancelled);

        Assert.Throws<InvalidOperationException>(() => flight.ChangeStatus(FlightStatus.Scheduled));
    }

    [TestMethod]
    public void BookTest_economy_creates_ticket_for_seat_1_with_base_price()
    {
        Passenger passenger = NewPassenger(1);

        Ticket ticket = flight.Book(passenger, SeatClass.Economy);

        Assert.AreEqual("PS101-001", ticket.Number);
        Assert.AreEqual("PS101", ticket.FlightNumber);
        Assert.AreEqual(1, ticket.SeatNumber);
        Assert.AreEqual(SeatClass.Economy, ticket.SeatClass);
        Assert.AreEqual(1000m, ticket.Price);
        Assert.AreSame(passenger, ticket.Passenger);
    }

    [TestMethod]
    public void BookTest_business_price_is_2_5_times_base_price()
    {
        flight.BasePrice = 2000m;

        Ticket ticket = flight.Book(NewPassenger(1), SeatClass.Business);

        Assert.AreEqual(5000m, ticket.Price);
    }

    [TestMethod]
    public void BookTest_first_class_price_is_4_times_base_price()
    {
        Ticket ticket = flight.Book(NewPassenger(1), SeatClass.First);

        Assert.AreEqual(4000m, ticket.Price);
    }

    [TestMethod]
    public void BookTest_second_passenger_gets_seat_2()
    {
        flight.Book(NewPassenger(1), SeatClass.Economy);

        Ticket second = flight.Book(NewPassenger(2), SeatClass.Economy);

        Assert.AreEqual(2, second.SeatNumber);
        Assert.AreEqual("PS101-002", second.Number);
    }

    [TestMethod]
    public void BookTest_ticket_is_added_to_flight_and_to_passenger()
    {
        Passenger passenger = NewPassenger(1);

        Ticket ticket = flight.Book(passenger, SeatClass.Economy);

        Assert.AreEqual(1, flight.Tickets.Count);
        Assert.AreSame(ticket, flight.Tickets[0]);
        Assert.AreEqual(1, passenger.Tickets.Count);
        Assert.AreSame(ticket, passenger.Tickets[0]);
    }

    [TestMethod]
    public void BookTest_null_passenger_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => flight.Book(null!, SeatClass.Economy));
    }

    [TestMethod]
    public void BookTest_no_free_seats_throws_InvalidOperationException()
    {
        for (int i = 1; i <= 10; i++)
            flight.Book(NewPassenger(i), SeatClass.Economy);

        Assert.Throws<InvalidOperationException>(() => flight.Book(NewPassenger(11), SeatClass.Economy));
    }

    [TestMethod]
    public void BookTest_same_passenger_twice_throws_InvalidOperationException()
    {
        Passenger passenger = NewPassenger(1);
        flight.Book(passenger, SeatClass.Economy);

        Assert.Throws<InvalidOperationException>(() => flight.Book(passenger, SeatClass.Business));
    }

    [TestMethod]
    public void BookTest_same_passenger_can_book_different_flights()
    {
        Flight another = new Flight("PS202", aircraft, destination, origin, departure.AddDays(1), arrival.AddDays(1));
        Passenger passenger = NewPassenger(1);

        flight.Book(passenger, SeatClass.Economy);
        another.Book(passenger, SeatClass.Economy);

        Assert.AreEqual(2, passenger.Tickets.Count);
    }

    [TestMethod]
    [DataRow(FlightStatus.Departed)]
    [DataRow(FlightStatus.Arrived)]
    [DataRow(FlightStatus.Cancelled)]
    public void BookTest_flight_already_departed_or_cancelled_throws_InvalidOperationException(FlightStatus status)
    {
        flight.ChangeStatus(status);

        Assert.Throws<InvalidOperationException>(() => flight.Book(NewPassenger(1), SeatClass.Economy));
    }

    [TestMethod]
    [DataRow(FlightStatus.Boarding)]
    [DataRow(FlightStatus.Delayed)]
    public void BookTest_boarding_or_delayed_flight_allows_booking(FlightStatus status)
    {
        flight.ChangeStatus(status);

        Ticket ticket = flight.Book(NewPassenger(1), SeatClass.Economy);

        Assert.AreEqual(1, ticket.SeatNumber);
    }

    [TestMethod]
    public void BookTest_after_cancellation_lowest_free_seat_is_reused()
    {
        Ticket first = flight.Book(NewPassenger(1), SeatClass.Economy);
        flight.Book(NewPassenger(2), SeatClass.Economy);
        flight.CancelBooking(first.Number);

        Ticket third = flight.Book(NewPassenger(3), SeatClass.Economy);

        Assert.AreEqual(1, third.SeatNumber);
    }

    [TestMethod]
    public void CancelBookingTest_existing_ticket_returns_true_and_is_removed_everywhere()
    {
        Passenger passenger = NewPassenger(1);
        Ticket ticket = flight.Book(passenger, SeatClass.Economy);

        bool cancelled = flight.CancelBooking(ticket.Number);

        Assert.IsTrue(cancelled);
        Assert.AreEqual(0, flight.Tickets.Count);
        Assert.AreEqual(0, passenger.Tickets.Count);
    }

    [TestMethod]
    public void CancelBookingTest_unknown_ticket_returns_false()
    {
        flight.Book(NewPassenger(1), SeatClass.Economy);

        Assert.IsFalse(flight.CancelBooking("PS101-999"));
        Assert.AreEqual(1, flight.Tickets.Count);
    }

    [TestMethod]
    [DataRow(FlightStatus.Departed)]
    [DataRow(FlightStatus.Arrived)]
    public void CancelBookingTest_flight_already_departed_throws_InvalidOperationException(FlightStatus status)
    {
        Ticket ticket = flight.Book(NewPassenger(1), SeatClass.Economy);
        flight.ChangeStatus(status);

        Assert.Throws<InvalidOperationException>(() => flight.CancelBooking(ticket.Number));
    }

    [TestMethod]
    public void GetAvailableSeatsTest_no_tickets_returns_aircraft_capacity()
    {
        Assert.AreEqual(10, flight.GetAvailableSeats());
    }

    [TestMethod]
    public void GetAvailableSeatsTest_decreases_after_booking()
    {
        flight.Book(NewPassenger(1), SeatClass.Economy);
        flight.Book(NewPassenger(2), SeatClass.Economy);

        Assert.AreEqual(8, flight.GetAvailableSeats());
    }

    [TestMethod]
    public void GetAvailableSeatsTest_is_restored_after_cancellation()
    {
        Ticket ticket = flight.Book(NewPassenger(1), SeatClass.Economy);

        flight.CancelBooking(ticket.Number);

        Assert.AreEqual(10, flight.GetAvailableSeats());
    }

    [TestMethod]
    public void PrintToDisplayTest_writes_number_airport_codes_and_status()
    {
        string output = TestData.CaptureConsole(() => flight.PrintToDisplay());

        Assert.IsTrue(output.Contains("PS101"));
        Assert.IsTrue(output.Contains("HRK"));
        Assert.IsTrue(output.Contains("KBP"));
        Assert.IsTrue(output.Contains("Scheduled"));
    }
}

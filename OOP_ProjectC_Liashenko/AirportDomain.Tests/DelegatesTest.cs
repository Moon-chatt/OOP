[TestClass]
public class DelegatesTest
{
    private Airport hub = null!;
    private Airport other = null!;
    private Flight morning = null!;
    private Flight evening = null!;
    private Flight longFlight = null!;

    [TestInitialize]
    public void Setup()
    {
        hub = TestData.CreateAirport("HRK", "Харків");
        other = TestData.CreateAirport("KBP", "Київ");
        DateTime day = new DateTime(2027, 1, 15);
        morning = TestData.CreateFlight("PS300", 10, hub, other, day.AddHours(8), 60);
        evening = TestData.CreateFlight("PS100", 10, hub, other, day.AddHours(19), 90);
        longFlight = TestData.CreateFlight("PS200", 10, hub, other, day.AddHours(13), 240);
        hub.AddFlight(morning);
        hub.AddFlight(evening);
        hub.AddFlight(longFlight);
    }

    [TestMethod]
    public void PredicateTest_FindFlights_returns_only_matching_flights()
    {
        Predicate<Flight> beforeNoon = f => f.DepartureTime.Hour < 12;

        List<Flight> result = hub.FindFlights(beforeNoon);

        Assert.AreEqual(1, result.Count);
        Assert.AreSame(morning, result[0]);
    }

    [TestMethod]
    public void PredicateTest_FindFlights_no_match_returns_empty_list()
    {
        List<Flight> result = hub.FindFlights(f => f.Number == "ZZ999");

        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void PredicateTest_FindFlights_method_group_can_be_used_as_predicate()
    {
        List<Flight> result = hub.FindFlights(IsScheduled);

        Assert.AreEqual(3, result.Count);
    }

    private static bool IsScheduled(Flight flight)
    {
        return flight.Status == FlightStatus.Scheduled;
    }

    [TestMethod]
    public void PredicateTest_FindFlights_null_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => hub.FindFlights(null!));
    }

    [TestMethod]
    public void FuncTest_SortFlights_by_number_orders_ascending()
    {
        List<Flight> result = hub.SortFlights(f => f.Number);

        Assert.AreEqual("PS100", result[0].Number);
        Assert.AreEqual("PS200", result[1].Number);
        Assert.AreEqual("PS300", result[2].Number);
    }

    [TestMethod]
    public void FuncTest_SortFlights_by_duration_orders_shortest_first()
    {
        List<Flight> result = hub.SortFlights(f => f.GetDuration());

        Assert.AreSame(morning, result[0]);
        Assert.AreSame(evening, result[1]);
        Assert.AreSame(longFlight, result[2]);
    }

    [TestMethod]
    public void FuncTest_SortFlights_does_not_change_original_order_of_Flights()
    {
        hub.SortFlights(f => f.Number);

        Assert.AreSame(morning, hub.Flights[0]);
        Assert.AreSame(evening, hub.Flights[1]);
    }

    [TestMethod]
    public void FuncTest_SortFlights_null_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => hub.SortFlights<string>(null!));
    }

    [TestMethod]
    public void ActionTest_ForEachTicket_calls_action_for_every_ticket()
    {
        morning.Book(TestData.CreatePassenger("AB000001"), SeatClass.Economy);
        morning.Book(TestData.CreatePassenger("AB000002"), SeatClass.Business);
        morning.Book(TestData.CreatePassenger("AB000003"), SeatClass.First);
        List<string> numbers = new List<string>();

        morning.ForEachTicket(t => numbers.Add(t.Number));

        Assert.AreEqual(3, numbers.Count);
        Assert.AreEqual("PS300-001", numbers[0]);
        Assert.AreEqual("PS300-003", numbers[2]);
    }

    [TestMethod]
    public void ActionTest_ForEachTicket_can_accumulate_sum_of_prices()
    {
        morning.Book(TestData.CreatePassenger("AB000001"), SeatClass.Economy);
        morning.Book(TestData.CreatePassenger("AB000002"), SeatClass.Business);
        decimal sum = 0;

        morning.ForEachTicket(t => sum += t.Price);

        Assert.AreEqual(3500m, sum);
    }

    [TestMethod]
    public void ActionTest_ForEachTicket_no_tickets_does_not_call_action()
    {
        int calls = 0;

        morning.ForEachTicket(t => calls++);

        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void ActionTest_ForEachTicket_allows_cancelling_inside_action()
    {
        morning.Book(TestData.CreatePassenger("AB000001"), SeatClass.Economy);
        morning.Book(TestData.CreatePassenger("AB000002"), SeatClass.Economy);

        morning.ForEachTicket(t => morning.CancelBooking(t.Number));

        Assert.AreEqual(0, morning.Tickets.Count);
    }

    [TestMethod]
    public void ActionTest_ForEachTicket_null_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => morning.ForEachTicket(null!));
    }

    [TestMethod]
    public void PredicateTest_GetTicketsWhere_returns_only_matching_tickets()
    {
        morning.Book(TestData.CreatePassenger("AB000001"), SeatClass.Economy);
        morning.Book(TestData.CreatePassenger("AB000002"), SeatClass.Business);
        morning.Book(TestData.CreatePassenger("AB000003"), SeatClass.Business);

        List<Ticket> result = morning.GetTicketsWhere(t => t.SeatClass == SeatClass.Business);

        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public void PredicateTest_GetTicketsWhere_null_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => morning.GetTicketsWhere(null!));
    }

    [TestMethod]
    public void AirlineActionTest_ForEachAircraft_visits_every_aircraft()
    {
        Airline airline = new Airline("Polissia Sky", "PS");
        airline.AddAircraft(TestData.CreateAircraft("UR-PSA", 100));
        airline.AddAircraft(TestData.CreateAircraft("UR-PSB", 50));
        int totalSeats = 0;

        airline.ForEachAircraft(a => totalSeats += a.Capacity);

        Assert.AreEqual(150, totalSeats);
    }

    [TestMethod]
    public void AirlineActionTest_ForEachAircraft_null_throws_ArgumentNullException()
    {
        Airline airline = new Airline("Polissia Sky", "PS");

        Assert.Throws<ArgumentNullException>(() => airline.ForEachAircraft(null!));
    }

    [TestMethod]
    public void AirlinePredicateTest_GetAircraftWhere_returns_matching_aircraft()
    {
        Airline airline = new Airline("Polissia Sky", "PS");
        airline.AddAircraft(TestData.CreateAircraft("UR-PSA", 200));
        airline.AddAircraft(TestData.CreateAircraft("UR-PSB", 50));
        airline.AddAircraft(TestData.CreateAircraft("UR-PSC", 150));

        List<Aircraft> big = airline.GetAircraftWhere(a => a.Capacity >= 150);

        Assert.AreEqual(2, big.Count);
    }

    [TestMethod]
    public void AirlinePredicateTest_GetAircraftWhere_null_throws_ArgumentNullException()
    {
        Airline airline = new Airline("Polissia Sky", "PS");

        Assert.Throws<ArgumentNullException>(() => airline.GetAircraftWhere(null!));
    }

    [TestMethod]
    public void CustomDelegateTest_default_PriceCalculator_gives_old_coefficients()
    {
        Assert.AreEqual(1000m, Flight.DefaultPriceCalculator(1000m, SeatClass.Economy));
        Assert.AreEqual(2500m, Flight.DefaultPriceCalculator(1000m, SeatClass.Business));
        Assert.AreEqual(4000m, Flight.DefaultPriceCalculator(1000m, SeatClass.First));
    }

    [TestMethod]
    public void CustomDelegateTest_new_flight_uses_default_PriceCalculator()
    {
        Ticket ticket = morning.Book(TestData.CreatePassenger(), SeatClass.Business);

        Assert.AreEqual(2500m, ticket.Price);
    }

    [TestMethod]
    public void CustomDelegateTest_lambda_changes_ticket_price()
    {
        morning.PriceCalculator = (basePrice, seatClass) => basePrice / 2;

        Ticket ticket = morning.Book(TestData.CreatePassenger(), SeatClass.First);

        Assert.AreEqual(500m, ticket.Price);
    }

    [TestMethod]
    public void CustomDelegateTest_discount_on_top_of_default_calculation()
    {
        morning.PriceCalculator = (basePrice, seatClass) => Flight.DefaultPriceCalculator(basePrice, seatClass) * 0.8m;

        Ticket ticket = morning.Book(TestData.CreatePassenger(), SeatClass.Business);

        Assert.AreEqual(2000m, ticket.Price);
    }

    [TestMethod]
    public void CustomDelegateTest_delegate_variable_can_be_invoked_directly()
    {
        PriceCalculator calculator = Flight.DefaultPriceCalculator;

        Assert.AreEqual(2500m, calculator(1000m, SeatClass.Business));
        Assert.AreEqual(2500m, calculator.Invoke(1000m, SeatClass.Business));
    }

    [TestMethod]
    public void CustomDelegateTest_calculator_applies_only_to_its_own_flight()
    {
        morning.PriceCalculator = (basePrice, seatClass) => 1m;

        Ticket ticket = evening.Book(TestData.CreatePassenger(), SeatClass.Economy);

        Assert.AreEqual(1000m, ticket.Price);
    }

    [TestMethod]
    public void CustomDelegateTest_calculator_returning_zero_throws_and_books_nothing()
    {
        morning.PriceCalculator = (basePrice, seatClass) => 0m;
        Passenger passenger = TestData.CreatePassenger();

        Assert.Throws<ArgumentOutOfRangeException>(() => morning.Book(passenger, SeatClass.Economy));

        Assert.AreEqual(0, morning.Tickets.Count);
        Assert.AreEqual(0, passenger.Tickets.Count);
    }

    [TestMethod]
    public void CustomDelegateTest_null_PriceCalculator_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => morning.PriceCalculator = null!);
    }

    [TestMethod]
    public void MulticastDelegateTest_Action_calls_all_added_methods_in_order()
    {
        List<string> log = new List<string>();
        Action<string> notify = message => log.Add("A:" + message);
        notify += message => log.Add("B:" + message);

        notify("x");

        Assert.AreEqual(2, log.Count);
        Assert.AreEqual("A:x", log[0]);
        Assert.AreEqual("B:x", log[1]);
    }

    [TestMethod]
    public void MulticastDelegateTest_removed_method_is_not_called()
    {
        List<string> log = new List<string>();
        Action<string> first = message => log.Add("first");
        Action<string>? notify = first;
        notify += message => log.Add("second");
        notify -= first;

        notify?.Invoke("x");

        Assert.AreEqual(1, log.Count);
        Assert.AreEqual("second", log[0]);
    }

    [TestMethod]
    public void FuncTest_Func_delegate_returns_value()
    {
        Func<Flight, int> seats = f => f.GetAvailableSeats();

        Assert.AreEqual(10, seats(morning));
        morning.Book(TestData.CreatePassenger(), SeatClass.Economy);
        Assert.AreEqual(9, seats(morning));
    }
}

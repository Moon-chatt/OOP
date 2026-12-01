[TestClass]
public class AirportTest
{
    private Airport airport = null!;
    private Airport other = null!;

    [TestInitialize]
    public void Setup()
    {
        airport = new Airport("Kharkiv International", "HRK", "Харків");
        other = TestData.CreateAirport("KBP", "Київ");
    }

    [TestMethod]
    public void ConstructorTest_valid_values_are_set_and_collections_are_empty()
    {
        Assert.AreEqual("Kharkiv International", airport.Name);
        Assert.AreEqual("HRK", airport.IataCode);
        Assert.AreEqual("Харків", airport.City);
        Assert.AreEqual(0, airport.Terminals.Count);
        Assert.AreEqual(0, airport.Flights.Count);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_name_throws_ArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => new Airport(name, "HRK", "Харків"));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_city_throws_ArgumentException(string city)
    {
        Assert.Throws<ArgumentException>(() => new Airport("Kharkiv International", "HRK", city));
    }

    [TestMethod]
    public void ConstructorTest_null_name_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Airport(null!, "HRK", "Харків"));
    }

    [TestMethod]
    [DataRow("HR")]
    [DataRow("hrk")]
    [DataRow("HRKK")]
    [DataRow("H1K")]
    [DataRow("")]
    public void ConstructorTest_incorrect_iata_code_throws_FormatException(string code)
    {
        Assert.Throws<FormatException>(() => new Airport("Kharkiv International", code, "Харків"));
    }

    [TestMethod]
    public void IataCodeSetter_incorrect_value_throws_FormatException()
    {
        Assert.Throws<FormatException>(() => airport.IataCode = "xx");
    }

    [TestMethod]
    public void IataCodeSetter_valid_value_changes_code()
    {
        airport.IataCode = "IEV";

        Assert.AreEqual("IEV", airport.IataCode);
    }

    [TestMethod]
    public void NameSetter_empty_value_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => airport.Name = "");
    }

    [TestMethod]
    public void CitySetter_empty_value_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => airport.City = " ");
    }

    [TestMethod]
    public void AddTerminalTest_returns_terminal_with_given_name_and_adds_it_to_Terminals()
    {
        Terminal terminal = airport.AddTerminal("Terminal 1");

        Assert.AreEqual("Terminal 1", terminal.Name);
        Assert.AreEqual(1, airport.Terminals.Count);
        Assert.AreSame(terminal, airport.Terminals[0]);
    }

    [TestMethod]
    public void AddTerminalTest_duplicate_name_ignoring_case_throws_InvalidOperationException()
    {
        airport.AddTerminal("Terminal 1");

        Assert.Throws<InvalidOperationException>(() => airport.AddTerminal("TERMINAL 1"));
    }

    [TestMethod]
    public void AddTerminalTest_empty_name_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => airport.AddTerminal(""));
    }

    [TestMethod]
    public void AddTerminalTest_two_airports_have_independent_terminals()
    {
        Terminal first = airport.AddTerminal("Terminal 1");
        Terminal second = other.AddTerminal("Terminal 1");

        Assert.AreNotSame(first, second);
        Assert.AreEqual(1, airport.Terminals.Count);
        Assert.AreEqual(1, other.Terminals.Count);
    }

    [TestMethod]
    public void AddFlightTest_flight_departing_from_airport_is_added()
    {
        Flight flight = TestData.CreateFlight("PS101", 180, airport, other);

        airport.AddFlight(flight);

        Assert.AreEqual(1, airport.Flights.Count);
        Assert.AreSame(flight, airport.Flights[0]);
    }

    [TestMethod]
    public void AddFlightTest_flight_arriving_to_airport_is_added()
    {
        Flight flight = TestData.CreateFlight("PS102", 180, other, airport);

        airport.AddFlight(flight);

        Assert.AreEqual(1, airport.Flights.Count);
    }

    [TestMethod]
    public void AddFlightTest_null_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => airport.AddFlight(null!));
    }

    [TestMethod]
    public void AddFlightTest_flight_not_related_to_airport_throws_InvalidOperationException()
    {
        Flight flight = TestData.CreateFlight("PS103", 180, other, TestData.CreateAirport("LWO", "Львів"));

        Assert.Throws<InvalidOperationException>(() => airport.AddFlight(flight));
    }

    [TestMethod]
    public void AddFlightTest_duplicate_flight_number_throws_InvalidOperationException()
    {
        airport.AddFlight(TestData.CreateFlight("PS101", 180, airport, other));

        Assert.Throws<InvalidOperationException>(
            () => airport.AddFlight(TestData.CreateFlight("PS101", 180, airport, other)));
    }

    [TestMethod]
    public void FindFlightTest_existing_number_returns_flight()
    {
        Flight flight = TestData.CreateFlight("PS101", 180, airport, other);
        airport.AddFlight(flight);

        Assert.AreSame(flight, airport.FindFlight("PS101"));
    }

    [TestMethod]
    public void FindFlightTest_unknown_number_returns_null()
    {
        airport.AddFlight(TestData.CreateFlight("PS101", 180, airport, other));

        Assert.IsNull(airport.FindFlight("PS999"));
    }

    [TestMethod]
    public void GetDeparturesTest_returns_only_departures_sorted_by_departure_time()
    {
        Flight late = TestData.CreateFlight("PS103", 180, airport, other, TestData.Departure.AddHours(5));
        Flight early = TestData.CreateFlight("PS101", 180, airport, other, TestData.Departure);
        Flight arriving = TestData.CreateFlight("PS102", 180, other, airport, TestData.Departure.AddHours(2));
        airport.AddFlight(late);
        airport.AddFlight(early);
        airport.AddFlight(arriving);

        List<Flight> departures = airport.GetDepartures();

        Assert.AreEqual(2, departures.Count);
        Assert.AreSame(early, departures[0]);
        Assert.AreSame(late, departures[1]);
    }

    [TestMethod]
    public void GetArrivalsTest_returns_only_arrivals_sorted_by_arrival_time()
    {
        Flight late = TestData.CreateFlight("PS203", 180, other, airport, TestData.Departure.AddHours(5));
        Flight early = TestData.CreateFlight("PS201", 180, other, airport, TestData.Departure);
        Flight departing = TestData.CreateFlight("PS202", 180, airport, other, TestData.Departure.AddHours(2));
        airport.AddFlight(late);
        airport.AddFlight(early);
        airport.AddFlight(departing);

        List<Flight> arrivals = airport.GetArrivals();

        Assert.AreEqual(2, arrivals.Count);
        Assert.AreSame(early, arrivals[0]);
        Assert.AreSame(late, arrivals[1]);
    }

    [TestMethod]
    public void GetDeparturesTest_no_flights_returns_empty_list()
    {
        Assert.AreEqual(0, airport.GetDepartures().Count);
    }

    [TestMethod]
    public void GetTotalGateCountTest_sums_gates_of_all_terminals()
    {
        Terminal first = airport.AddTerminal("Terminal 1");
        Terminal second = airport.AddTerminal("Terminal 2");
        first.AddGate("A1");
        first.AddGate("A2");
        second.AddGate("B1");

        Assert.AreEqual(3, airport.GetTotalGateCount());
    }

    [TestMethod]
    public void GetTotalGateCountTest_no_terminals_returns_0()
    {
        Assert.AreEqual(0, airport.GetTotalGateCount());
    }
}

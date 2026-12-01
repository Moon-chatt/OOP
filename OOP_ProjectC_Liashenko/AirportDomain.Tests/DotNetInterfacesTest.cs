[DoNotParallelize]
[TestClass]
public class DotNetInterfacesTest
{

    [TestMethod]
    public void ICloneableTest_clone_has_the_same_values_but_is_another_object()
    {
        Aircraft original = new Aircraft("Airbus A320", "UR-PSB", 170);

        Aircraft copy = original.Clone();

        Assert.AreNotSame(original, copy);
        Assert.AreEqual("Airbus A320", copy.Model);
        Assert.AreEqual("UR-PSB", copy.RegistrationNumber);
        Assert.AreEqual(170, copy.Capacity);
    }

    [TestMethod]
    public void ICloneableTest_changing_clone_does_not_change_original()
    {
        Aircraft original = new Aircraft("Airbus A320", "UR-PSB", 170);

        Aircraft copy = original.Clone();
        copy.Capacity = 200;

        Assert.AreEqual(170, original.Capacity);
    }

    [TestMethod]
    public void ICloneableTest_works_through_interface_variable()
    {
        ICloneable cloneable = new Aircraft("Airbus A320", "UR-PSB", 170);

        object copy = cloneable.Clone();

        Assert.IsTrue(copy is Aircraft);
        Assert.AreEqual(170, ((Aircraft)copy).Capacity);
    }

    [TestMethod]
    public void IComparableTest_aircraft_are_compared_by_capacity()
    {
        Aircraft small = TestData.CreateAircraft("UR-AAA", 100);
        Aircraft large = TestData.CreateAircraft("UR-BBB", 200);

        Assert.IsTrue(small.CompareTo(large) < 0);
        Assert.IsTrue(large.CompareTo(small) > 0);
        Assert.AreEqual(0, small.CompareTo(TestData.CreateAircraft("UR-CCC", 100)));
    }

    [TestMethod]
    public void IComparableTest_aircraft_compared_with_null_is_greater()
    {
        Assert.AreEqual(1, TestData.CreateAircraft().CompareTo(null));
    }

    [TestMethod]
    public void IComparableTest_list_of_aircraft_is_sorted_by_capacity()
    {
        List<Aircraft> list = new List<Aircraft>
        {
            TestData.CreateAircraft("UR-AAA", 300),
            TestData.CreateAircraft("UR-BBB", 100),
            TestData.CreateAircraft("UR-CCC", 200)
        };

        list.Sort();

        Assert.AreEqual(100, list[0].Capacity);
        Assert.AreEqual(200, list[1].Capacity);
        Assert.AreEqual(300, list[2].Capacity);
    }

    [TestMethod]
    public void IComparableTest_flights_are_compared_by_departure_time()
    {
        Flight early = TestData.CreateFlight("PS101", 180, null, null, TestData.Departure);
        Flight late = TestData.CreateFlight("PS102", 180, null, null, TestData.Departure.AddHours(3));

        Assert.IsTrue(early.CompareTo(late) < 0);
        Assert.IsTrue(late.CompareTo(early) > 0);
        Assert.AreEqual(1, early.CompareTo(null));
    }

    [TestMethod]
    public void IComparableTest_list_of_flights_is_sorted_by_departure_time()
    {
        Flight third = TestData.CreateFlight("PS103", 180, null, null, TestData.Departure.AddHours(6));
        Flight first = TestData.CreateFlight("PS101", 180, null, null, TestData.Departure);
        Flight second = TestData.CreateFlight("PS102", 180, null, null, TestData.Departure.AddHours(3));
        List<Flight> list = new List<Flight> { third, first, second };

        list.Sort();

        Assert.AreSame(first, list[0]);
        Assert.AreSame(second, list[1]);
        Assert.AreSame(third, list[2]);
    }

    [TestMethod]
    public void IComparableTest_tickets_are_compared_by_seat_number()
    {
        Passenger passenger = TestData.CreatePassenger();
        Ticket first = new Ticket("PS101-001", "PS101", passenger, SeatClass.Economy, 1, 1000m);
        Ticket second = new Ticket("PS101-005", "PS101", passenger, SeatClass.Economy, 5, 1000m);

        Assert.IsTrue(first.CompareTo(second) < 0);
        Assert.IsTrue(second.CompareTo(first) > 0);
        Assert.AreEqual(1, first.CompareTo(null));
    }

    [TestMethod]
    public void MultipleInterfacesTest_flight_implements_three_interfaces()
    {
        Assert.IsTrue(typeof(IBookable).IsAssignableFrom(typeof(Flight)));
        Assert.IsTrue(typeof(IPrintable).IsAssignableFrom(typeof(Flight)));
        Assert.IsTrue(typeof(IComparable<Flight>).IsAssignableFrom(typeof(Flight)));
    }

    [TestMethod]
    public void MultipleInterfacesTest_aircraft_implements_ICloneable_and_IComparable()
    {
        Assert.IsTrue(typeof(ICloneable).IsAssignableFrom(typeof(Aircraft)));
        Assert.IsTrue(typeof(IComparable<Aircraft>).IsAssignableFrom(typeof(Aircraft)));
    }

    [TestMethod]
    public void MultipleInterfacesTest_ticket_implements_IPrintable_and_IComparable()
    {
        Assert.IsTrue(typeof(IPrintable).IsAssignableFrom(typeof(Ticket)));
        Assert.IsTrue(typeof(IComparable<Ticket>).IsAssignableFrom(typeof(Ticket)));
    }

    [TestMethod]
    public void IEnumerableTest_foreach_iterates_over_fleet()
    {
        Airline airline = new Airline("Polissia Sky", "PS");
        airline.AddAircraft(TestData.CreateAircraft("UR-AAA", 100));
        airline.AddAircraft(TestData.CreateAircraft("UR-BBB", 200));

        int total = 0;
        int count = 0;
        foreach (Aircraft aircraft in airline)
        {
            total += aircraft.Capacity;
            count++;
        }

        Assert.AreEqual(2, count);
        Assert.AreEqual(300, total);
    }

    [TestMethod]
    public void IEnumerableTest_empty_airline_has_nothing_to_iterate()
    {
        Airline airline = new Airline("Polissia Sky", "PS");

        int count = 0;
        foreach (Aircraft aircraft in airline)
            count++;

        Assert.AreEqual(0, count);
    }

    [TestMethod]
    public void IEnumerableTest_linq_works_with_airline()
    {
        Airline airline = new Airline("Polissia Sky", "PS");
        airline.AddAircraft(TestData.CreateAircraft("UR-AAA", 100));
        airline.AddAircraft(TestData.CreateAircraft("UR-BBB", 200));
        airline.AddAircraft(TestData.CreateAircraft("UR-CCC", 300));

        List<string> large = airline.Where(a => a.Capacity > 150).Select(a => a.RegistrationNumber).ToList();

        Assert.AreEqual(2, large.Count);
        Assert.AreEqual("UR-BBB", large[0]);
        Assert.AreEqual("UR-CCC", large[1]);
    }

    [TestMethod]
    public void IEnumerableTest_works_through_interface_variable()
    {
        Airline airline = new Airline("Polissia Sky", "PS");
        airline.AddAircraft(TestData.CreateAircraft("UR-AAA", 100));
        IEnumerable<Aircraft> fleet = airline;

        Assert.AreEqual(1, fleet.Count());
    }
}

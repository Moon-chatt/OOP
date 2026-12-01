[TestClass]
public class AirlineTest
{
    private Airline airline = null!;

    [TestInitialize]
    public void Setup()
    {
        airline = new Airline("Test Airlines", "PS");
    }

    [TestMethod]
    public void ConstructorTest_valid_values_are_set_and_fleet_is_empty()
    {
        Assert.AreEqual("Test Airlines", airline.Name);
        Assert.AreEqual("PS", airline.Code);
        Assert.AreEqual(0, airline.Fleet.Count);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_name_throws_ArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => new Airline(name, "PS"));
    }

    [TestMethod]
    public void ConstructorTest_null_name_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Airline(null!, "PS"));
    }

    [TestMethod]
    [DataRow("P")]
    [DataRow("ps")]
    [DataRow("PSAB")]
    [DataRow("P-S")]
    [DataRow("")]
    public void ConstructorTest_incorrect_code_throws_FormatException(string code)
    {
        Assert.Throws<FormatException>(() => new Airline("Test Airlines", code));
    }

    [TestMethod]
    public void NameSetter_empty_value_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => airline.Name = "");
    }

    [TestMethod]
    public void CodeSetter_valid_value_changes_code()
    {
        airline.Code = "AZ1";

        Assert.AreEqual("AZ1", airline.Code);
    }

    [TestMethod]
    public void CodeSetter_incorrect_value_throws_FormatException()
    {
        Assert.Throws<FormatException>(() => airline.Code = "a");
    }

    [TestMethod]
    public void AddAircraftTest_aircraft_appears_in_fleet()
    {
        Aircraft aircraft = TestData.CreateAircraft();

        airline.AddAircraft(aircraft);

        Assert.AreEqual(1, airline.Fleet.Count);
        Assert.AreSame(aircraft, airline.Fleet[0]);
    }

    [TestMethod]
    public void AddAircraftTest_null_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => airline.AddAircraft(null!));
    }

    [TestMethod]
    public void AddAircraftTest_duplicate_registration_number_throws_InvalidOperationException()
    {
        airline.AddAircraft(TestData.CreateAircraft("UR-PSA"));

        Assert.Throws<InvalidOperationException>(() => airline.AddAircraft(TestData.CreateAircraft("UR-PSA")));
    }

    [TestMethod]
    public void RemoveAircraftTest_existing_aircraft_returns_true_and_is_removed()
    {
        airline.AddAircraft(TestData.CreateAircraft("UR-PSA"));

        bool removed = airline.RemoveAircraft("UR-PSA");

        Assert.IsTrue(removed);
        Assert.AreEqual(0, airline.Fleet.Count);
    }

    [TestMethod]
    public void RemoveAircraftTest_unknown_registration_number_returns_false()
    {
        airline.AddAircraft(TestData.CreateAircraft("UR-PSA"));

        Assert.IsFalse(airline.RemoveAircraft("UR-XXX"));
        Assert.AreEqual(1, airline.Fleet.Count);
    }

    [TestMethod]
    public void RemoveAircraftTest_aircraft_object_remains_usable_after_removal_from_fleet()
    {
        Aircraft aircraft = TestData.CreateAircraft("UR-PSA", 150);
        airline.AddAircraft(aircraft);

        airline.RemoveAircraft("UR-PSA");

        Assert.AreEqual("UR-PSA", aircraft.RegistrationNumber);
        Assert.AreEqual(150, aircraft.Capacity);
    }

    [TestMethod]
    public void FindAircraftTest_existing_registration_number_returns_aircraft()
    {
        Aircraft aircraft = TestData.CreateAircraft("UR-PSA");
        airline.AddAircraft(aircraft);

        Assert.AreSame(aircraft, airline.FindAircraft("UR-PSA"));
    }

    [TestMethod]
    public void FindAircraftTest_unknown_registration_number_returns_null()
    {
        airline.AddAircraft(TestData.CreateAircraft("UR-PSA"));

        Assert.IsNull(airline.FindAircraft("UR-XXX"));
    }

    [TestMethod]
    public void GetTotalCapacityTest_returns_sum_of_capacities()
    {
        airline.AddAircraft(TestData.CreateAircraft("UR-PSA", 180));
        airline.AddAircraft(TestData.CreateAircraft("UR-PSB", 120));

        Assert.AreEqual(300, airline.GetTotalCapacity());
    }

    [TestMethod]
    public void GetTotalCapacityTest_empty_fleet_returns_0()
    {
        Assert.AreEqual(0, airline.GetTotalCapacity());
    }
}

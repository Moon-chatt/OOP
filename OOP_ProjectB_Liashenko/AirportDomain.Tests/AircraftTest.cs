[TestClass]
public class AircraftTest
{
    [TestMethod]
    public void ConstructorTest_valid_values_are_set()
    {
        Aircraft aircraft = new Aircraft("Boeing 737-800", "UR-PSA", 180);

        Assert.AreEqual("Boeing 737-800", aircraft.Model);
        Assert.AreEqual("UR-PSA", aircraft.RegistrationNumber);
        Assert.AreEqual(180, aircraft.Capacity);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_model_throws_ArgumentException(string model)
    {
        Assert.Throws<ArgumentException>(() => new Aircraft(model, "UR-PSA", 180));
    }

    [TestMethod]
    public void ConstructorTest_null_model_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Aircraft(null!, "UR-PSA", 180));
    }

    [TestMethod]
    [DataRow("UR75")]
    [DataRow("ur-psa")]
    [DataRow("URPSA")]
    [DataRow("123-ABC")]
    [DataRow("UR-PS")]
    [DataRow("UR-PSABCD")]
    [DataRow("")]
    public void ConstructorTest_incorrect_registration_number_throws_FormatException(string registration)
    {
        Assert.Throws<FormatException>(() => new Aircraft("Boeing 737-800", registration, 180));
    }

    [TestMethod]
    [DataRow("UR-PSA")]
    [DataRow("N-123")]
    [DataRow("UR-82060")]
    public void ConstructorTest_correct_registration_number_is_accepted(string registration)
    {
        Aircraft aircraft = new Aircraft("Boeing 737-800", registration, 180);

        Assert.AreEqual(registration, aircraft.RegistrationNumber);
    }

    [TestMethod]
    [DataRow(-5)]
    [DataRow(0)]
    [DataRow(9)]
    [DataRow(851)]
    public void ConstructorTest_capacity_out_of_range_throws_ArgumentOutOfRangeException(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Aircraft("Boeing 737-800", "UR-PSA", capacity));
    }

    [TestMethod]
    [DataRow(10)]
    [DataRow(850)]
    public void ConstructorTest_boundary_capacity_is_accepted(int capacity)
    {
        Aircraft aircraft = new Aircraft("Boeing 737-800", "UR-PSA", capacity);

        Assert.AreEqual(capacity, aircraft.Capacity);
    }

    [TestMethod]
    public void ModelSetter_valid_value_changes_model()
    {
        Aircraft aircraft = TestData.CreateAircraft();

        aircraft.Model = "Airbus A320";

        Assert.AreEqual("Airbus A320", aircraft.Model);
    }

    [TestMethod]
    public void ModelSetter_empty_value_throws_ArgumentException()
    {
        Aircraft aircraft = TestData.CreateAircraft();

        Assert.Throws<ArgumentException>(() => aircraft.Model = "");
    }

    [TestMethod]
    public void RegistrationNumberSetter_valid_value_changes_number()
    {
        Aircraft aircraft = TestData.CreateAircraft();

        aircraft.RegistrationNumber = "UR-ABC";

        Assert.AreEqual("UR-ABC", aircraft.RegistrationNumber);
    }

    [TestMethod]
    public void RegistrationNumberSetter_incorrect_value_throws_FormatException()
    {
        Aircraft aircraft = TestData.CreateAircraft();

        Assert.Throws<FormatException>(() => aircraft.RegistrationNumber = "ur-abc");
    }

    [TestMethod]
    public void CapacitySetter_valid_value_changes_capacity()
    {
        Aircraft aircraft = TestData.CreateAircraft();

        aircraft.Capacity = 200;

        Assert.AreEqual(200, aircraft.Capacity);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(851)]
    public void CapacitySetter_out_of_range_throws_ArgumentOutOfRangeException(int capacity)
    {
        Aircraft aircraft = TestData.CreateAircraft();

        Assert.Throws<ArgumentOutOfRangeException>(() => aircraft.Capacity = capacity);
    }
}

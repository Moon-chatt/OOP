[TestClass]
public class CrewMemberTest
{
    private CrewMember member = null!;

    [TestInitialize]
    public void Setup()
    {
        member = new CrewMember("Олег", "Коваленко", new DateTime(1985, 3, 10), CrewRole.Captain, "KH1234");
    }

    [TestMethod]
    public void ConstructorTest_valid_values_are_set()
    {
        Assert.AreEqual("Олег", member.FirstName);
        Assert.AreEqual("Коваленко", member.LastName);
        Assert.AreEqual(new DateTime(1985, 3, 10), member.BirthDate);
        Assert.AreEqual(CrewRole.Captain, member.Role);
        Assert.AreEqual("KH1234", member.LicenseNumber);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_first_name_throws_ArgumentException(string firstName)
    {
        Assert.Throws<ArgumentException>(
            () => new CrewMember(firstName, "Коваленко", new DateTime(1985, 3, 10), CrewRole.Captain, "KH1234"));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_last_name_throws_ArgumentException(string lastName)
    {
        Assert.Throws<ArgumentException>(
            () => new CrewMember("Олег", lastName, new DateTime(1985, 3, 10), CrewRole.Captain, "KH1234"));
    }

    [TestMethod]
    public void ConstructorTest_null_last_name_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new CrewMember("Олег", null!, new DateTime(1985, 3, 10), CrewRole.Captain, "KH1234"));
    }

    [TestMethod]
    public void ConstructorTest_future_birth_date_throws_ArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new CrewMember("Олег", "Коваленко", DateTime.Today.AddDays(1), CrewRole.Captain, "KH1234"));
    }

    [TestMethod]
    public void ConstructorTest_age_under_18_throws_ArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new CrewMember("Олег", "Коваленко", DateTime.Today.AddYears(-18).AddDays(1), CrewRole.Captain, "KH1234"));
    }

    [TestMethod]
    public void ConstructorTest_exactly_18_years_is_accepted()
    {
        CrewMember adult = new CrewMember("Олег", "Коваленко", DateTime.Today.AddYears(-18), CrewRole.FlightAttendant, "KH1234");

        Assert.AreEqual(18, adult.GetAge());
    }

    [TestMethod]
    public void ConstructorTest_undefined_role_throws_ArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new CrewMember("Олег", "Коваленко", new DateTime(1985, 3, 10), (CrewRole)99, "KH1234"));
    }

    [TestMethod]
    [DataRow("KH123")]
    [DataRow("kh1234")]
    [DataRow("K1234")]
    [DataRow("KH12345")]
    [DataRow("1234KH")]
    [DataRow("")]
    public void ConstructorTest_incorrect_license_number_throws_FormatException(string license)
    {
        Assert.Throws<FormatException>(
            () => new CrewMember("Олег", "Коваленко", new DateTime(1985, 3, 10), CrewRole.Captain, license));
    }

    [TestMethod]
    public void FirstNameSetter_empty_value_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => member.FirstName = "");
    }

    [TestMethod]
    public void BirthDateSetter_age_under_18_throws_ArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => member.BirthDate = DateTime.Today.AddYears(-10));
    }

    [TestMethod]
    public void RoleSetter_valid_value_changes_role()
    {
        member.Role = CrewRole.Engineer;

        Assert.AreEqual(CrewRole.Engineer, member.Role);
    }

    [TestMethod]
    public void RoleSetter_undefined_value_throws_ArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => member.Role = (CrewRole)0);
    }

    [TestMethod]
    public void LicenseNumberSetter_incorrect_value_throws_FormatException()
    {
        Assert.Throws<FormatException>(() => member.LicenseNumber = "abc");
    }

    [TestMethod]
    public void GetFullNameTest_returns_last_name_then_first_name()
    {
        Assert.AreEqual("Коваленко Олег", member.GetFullName());
    }

    [TestMethod]
    public void GetAgeTest_birthday_today_returns_full_years()
    {
        CrewMember m = new CrewMember("Олег", "Коваленко", DateTime.Today.AddYears(-40), CrewRole.Captain, "KH1234");

        Assert.AreEqual(40, m.GetAge());
    }

    [TestMethod]
    public void GetAgeTest_birthday_tomorrow_returns_one_year_less()
    {
        CrewMember m = new CrewMember("Олег", "Коваленко", DateTime.Today.AddYears(-40).AddDays(1), CrewRole.Captain, "KH1234");

        Assert.AreEqual(39, m.GetAge());
    }
}

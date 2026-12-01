[DoNotParallelize]
[TestClass]
public class PersonTest
{

    [TestMethod]
    public void PersonTest_class_is_abstract()
    {
        Assert.IsTrue(typeof(Person).IsAbstract);
    }

    [TestMethod]
    public void InheritanceTest_passenger_and_crew_member_are_persons()
    {
        Assert.IsTrue(TestData.CreatePassenger() is Person);
        Assert.IsTrue(TestData.CreateCrewMember() is Person);
    }

    [TestMethod]
    public void InheritanceTest_person_implements_IPerson_and_IPrintable()
    {
        Assert.IsTrue(typeof(IPerson).IsAssignableFrom(typeof(Person)));
        Assert.IsTrue(typeof(IPrintable).IsAssignableFrom(typeof(Person)));
    }

    [TestMethod]
    public void AbstractPropertyTest_category_is_overridden_in_derived_classes()
    {
        Person passenger = TestData.CreatePassenger();
        Person crew = TestData.CreateCrewMember();

        Assert.AreEqual("Пасажир", passenger.Category);
        Assert.AreEqual("Екіпаж", crew.Category);
    }

    [TestMethod]
    public void AbstractPropertyTest_min_age_is_overridden_in_derived_classes()
    {
        Person passenger = TestData.CreatePassenger();
        Person crew = TestData.CreateCrewMember();

        Assert.AreEqual(0, passenger.MinAge);
        Assert.AreEqual(18, crew.MinAge);
    }

    [TestMethod]
    public void BaseClassTest_names_are_validated_for_derived_classes()
    {
        Person passenger = TestData.CreatePassenger();

        Assert.Throws<ArgumentException>(() => passenger.FirstName = "");
        Assert.Throws<ArgumentException>(() => passenger.LastName = "   ");
    }

    [TestMethod]
    public void BaseClassTest_infant_passenger_is_allowed()
    {
        Passenger baby = new Passenger("Софія", "Петренко", DateTime.Today.AddMonths(-6), "AB123456");

        Assert.AreEqual(0, baby.GetAge());
    }

    [TestMethod]
    public void BaseClassTest_crew_member_younger_than_min_age_throws_ArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CrewMember("Олег", "Коваленко", DateTime.Today.AddYears(-17), CrewRole.Captain, "KH1234"));
    }

    [TestMethod]
    public void BaseClassTest_crew_member_exactly_min_age_is_allowed()
    {
        CrewMember member = new CrewMember("Олег", "Коваленко", DateTime.Today.AddYears(-18), CrewRole.Captain, "KH1234");

        Assert.AreEqual(18, member.GetAge());
    }

    [TestMethod]
    public void BaseClassTest_ToString_contains_category_and_full_name()
    {
        Person passenger = TestData.CreatePassenger();

        Assert.AreEqual("Пасажир: Петренко Іван", passenger.ToString());
    }

    [TestMethod]
    public void PolymorphismTest_virtual_method_calls_overridden_version_of_dynamic_type()
    {
        List<Person> people = new List<Person>
        {
            TestData.CreatePassenger(),
            TestData.CreateCrewMember(CrewRole.Captain, "KH1234")
        };

        string passengerOutput = TestData.CaptureConsole(() => people[0].PrintToDisplay());
        string crewOutput = TestData.CaptureConsole(() => people[1].PrintToDisplay());

        Assert.IsTrue(passengerOutput.Contains("Пасажир: Петренко Іван"));
        Assert.IsTrue(passengerOutput.Contains("AB123456"));
        Assert.IsFalse(passengerOutput.Contains("Посада"));

        Assert.IsTrue(crewOutput.Contains("Екіпаж: Коваленко Олег"));
        Assert.IsTrue(crewOutput.Contains("Captain"));
        Assert.IsTrue(crewOutput.Contains("KH1234"));
        Assert.IsFalse(crewOutput.Contains("Паспорт"));
    }

    [TestMethod]
    public void PolymorphismTest_passenger_output_shows_tickets_count_and_total_spent()
    {
        Flight flight = TestData.CreateFlight("PS101", 20);
        Passenger passenger = TestData.CreatePassenger();
        flight.Book(passenger, SeatClass.Business);
        Person person = passenger;

        string output = TestData.CaptureConsole(() => person.PrintToDisplay());

        Assert.IsTrue(output.Contains("квитків: 1"));
        Assert.IsTrue(output.Contains("2500"));
    }

    [TestMethod]
    public void PolymorphismTest_IPrintable_list_prints_objects_of_different_classes()
    {
        Flight flight = TestData.CreateFlight("PS101", 20);
        Passenger passenger = TestData.CreatePassenger();
        Ticket ticket = flight.Book(passenger, SeatClass.Economy);
        List<IPrintable> items = new List<IPrintable>
        {
            flight, ticket, passenger, TestData.CreateCrewMember()
        };

        string output = TestData.CaptureConsole(() =>
        {
            foreach (IPrintable item in items)
                item.PrintToDisplay();
        });

        Assert.IsTrue(output.Contains("Рейс PS101"));
        Assert.IsTrue(output.Contains("Квиток PS101-001"));
        Assert.IsTrue(output.Contains("Пасажир: Петренко Іван"));
        Assert.IsTrue(output.Contains("Екіпаж: Коваленко Олег"));
    }

    [TestMethod]
    public void PolymorphismTest_IPerson_list_works_with_both_derived_classes()
    {
        List<IPerson> people = new List<IPerson> { TestData.CreatePassenger(), TestData.CreateCrewMember() };

        int totalAge = 0;
        foreach (IPerson person in people)
            totalAge += person.GetAge();

        Assert.AreEqual(people[0].GetAge() + people[1].GetAge(), totalAge);
    }
}

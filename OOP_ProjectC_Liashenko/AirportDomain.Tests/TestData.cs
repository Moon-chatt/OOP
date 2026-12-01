public static class TestData
{
    public static readonly DateTime Departure = new DateTime(2027, 1, 15, 10, 0, 0);

    public static Aircraft CreateAircraft(string registration = "UR-PSA", int capacity = 180)
    {
        return new Aircraft("Boeing 737-800", registration, capacity);
    }

    public static Airport CreateAirport(string iataCode = "HRK", string city = "Харків")
    {
        return new Airport("Test Airport", iataCode, city);
    }

    public static Passenger CreatePassenger(string passport = "AB123456")
    {
        return new Passenger("Іван", "Петренко", new DateTime(1995, 5, 20), passport);
    }

    public static CrewMember CreateCrewMember(CrewRole role = CrewRole.Captain, string license = "KH1234")
    {
        return new CrewMember("Олег", "Коваленко", new DateTime(1985, 3, 10), role, license);
    }

    public static Flight CreateFlight(string number = "PS101", int capacity = 180,
                                      Airport? origin = null, Airport? destination = null,
                                      DateTime? departure = null, int durationMinutes = 90)
    {
        DateTime dep = departure ?? Departure;
        return new Flight(
            number,
            CreateAircraft("UR-PSA", capacity),
            origin ?? CreateAirport("HRK", "Харків"),
            destination ?? CreateAirport("KBP", "Київ"),
            dep,
            dep.AddMinutes(durationMinutes));
    }

    public static string CaptureConsole(Action action)
    {
        TextWriter original = Console.Out;
        StringWriter writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            action();
        }
        finally
        {
            Console.SetOut(original);
        }
        return writer.ToString();
    }
}

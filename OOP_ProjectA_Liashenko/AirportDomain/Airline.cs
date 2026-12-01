public class Airline
{

    public string Name
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public string Code
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public IReadOnlyList<Aircraft> Fleet
    {
        get => throw new NotImplementedException();
    }

    public Airline(string name, string code)
    {
        throw new NotImplementedException();
    }

    public void AddAircraft(Aircraft aircraft)
    {
        throw new NotImplementedException();
    }

    public bool RemoveAircraft(string registrationNumber)
    {
        throw new NotImplementedException();
    }

    public Aircraft? FindAircraft(string registrationNumber)
    {
        throw new NotImplementedException();
    }

    public int GetTotalCapacity()
    {
        throw new NotImplementedException();
    }
}

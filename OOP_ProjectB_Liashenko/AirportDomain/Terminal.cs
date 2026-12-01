public class Terminal
{
    private readonly List<Gate> gates = new List<Gate>();
    private string name = string.Empty;

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Назва терміналу не може бути порожньою.", nameof(Name));
            name = value;
        }
    }

    public IReadOnlyList<Gate> Gates => gates;

    public Terminal(string name)
    {
        Name = name;
    }

    public Gate AddGate(string number)
    {
        Gate gate = new Gate(number);
        if (gates.Any(g => g.Number == gate.Number))
            throw new InvalidOperationException("Вихід з таким номером уже існує.");
        gates.Add(gate);
        return gate;
    }

    public int GetGateCount()
    {
        return gates.Count;
    }

    public List<Gate> GetFreeGates()
    {
        return gates.Where(g => !g.IsOccupied).ToList();
    }
}

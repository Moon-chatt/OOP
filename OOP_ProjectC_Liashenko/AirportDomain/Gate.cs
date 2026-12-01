public class Gate
{
    private string number = string.Empty;

    public string Number
    {
        get => number;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Номер виходу не може бути порожнім.", nameof(Number));
            number = value;
        }
    }

    public bool IsOccupied { get; private set; }

    public Gate(string number)
    {
        Number = number;
    }

    public void Occupy()
    {
        if (IsOccupied)
            throw new InvalidOperationException("Вихід уже зайнятий.");
        IsOccupied = true;
    }

    public void Release()
    {
        if (!IsOccupied)
            throw new InvalidOperationException("Вихід уже вільний.");
        IsOccupied = false;
    }
}

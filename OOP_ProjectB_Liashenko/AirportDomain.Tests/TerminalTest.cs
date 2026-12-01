[TestClass]
public class TerminalTest
{
    private Terminal terminal = null!;

    [TestInitialize]
    public void Setup()
    {
        terminal = new Terminal("Terminal 1");
    }

    [TestMethod]
    public void ConstructorTest_valid_name_is_set_and_gates_are_empty()
    {
        Assert.AreEqual("Terminal 1", terminal.Name);
        Assert.AreEqual(0, terminal.Gates.Count);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_name_throws_ArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => new Terminal(name));
    }

    [TestMethod]
    public void ConstructorTest_null_name_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Terminal(null!));
    }

    [TestMethod]
    public void NameSetter_valid_value_changes_name()
    {
        terminal.Name = "Terminal 2";

        Assert.AreEqual("Terminal 2", terminal.Name);
    }

    [TestMethod]
    public void NameSetter_empty_value_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => terminal.Name = " ");
    }

    [TestMethod]
    public void AddGateTest_returns_gate_with_given_number_and_adds_it_to_Gates()
    {
        Gate gate = terminal.AddGate("A1");

        Assert.AreEqual("A1", gate.Number);
        Assert.AreEqual(1, terminal.Gates.Count);
        Assert.AreSame(gate, terminal.Gates[0]);
    }

    [TestMethod]
    public void AddGateTest_duplicate_number_throws_InvalidOperationException()
    {
        terminal.AddGate("A1");

        Assert.Throws<InvalidOperationException>(() => terminal.AddGate("A1"));
    }

    [TestMethod]
    public void AddGateTest_empty_number_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => terminal.AddGate(""));
    }

    [TestMethod]
    public void GetGateCountTest_three_gates_returns_3()
    {
        terminal.AddGate("A1");
        terminal.AddGate("A2");
        terminal.AddGate("A3");

        Assert.AreEqual(3, terminal.GetGateCount());
    }

    [TestMethod]
    public void GetGateCountTest_no_gates_returns_0()
    {
        Assert.AreEqual(0, terminal.GetGateCount());
    }

    [TestMethod]
    public void GetFreeGatesTest_returns_only_not_occupied_gates()
    {
        Gate first = terminal.AddGate("A1");
        Gate second = terminal.AddGate("A2");
        first.Occupy();

        List<Gate> free = terminal.GetFreeGates();

        Assert.AreEqual(1, free.Count);
        Assert.AreSame(second, free[0]);
    }

    [TestMethod]
    public void GetFreeGatesTest_all_gates_occupied_returns_empty_list()
    {
        terminal.AddGate("A1").Occupy();
        terminal.AddGate("A2").Occupy();

        Assert.AreEqual(0, terminal.GetFreeGates().Count);
    }
}

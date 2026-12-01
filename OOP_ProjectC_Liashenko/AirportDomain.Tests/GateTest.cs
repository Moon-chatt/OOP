[TestClass]
public class GateTest
{
    [TestMethod]
    public void ConstructorTest_valid_number_is_set_and_gate_is_free()
    {
        Gate gate = new Gate("A1");

        Assert.AreEqual("A1", gate.Number);
        Assert.IsFalse(gate.IsOccupied);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ConstructorTest_empty_number_throws_ArgumentException(string number)
    {
        Assert.Throws<ArgumentException>(() => new Gate(number));
    }

    [TestMethod]
    public void ConstructorTest_null_number_throws_ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Gate(null!));
    }

    [TestMethod]
    public void NumberSetter_valid_value_changes_number()
    {
        Gate gate = new Gate("A1");

        gate.Number = "B7";

        Assert.AreEqual("B7", gate.Number);
    }

    [TestMethod]
    public void NumberSetter_empty_value_throws_ArgumentException()
    {
        Gate gate = new Gate("A1");

        Assert.Throws<ArgumentException>(() => gate.Number = "");
    }

    [TestMethod]
    public void OccupyTest_free_gate_becomes_occupied()
    {
        Gate gate = new Gate("A1");

        gate.Occupy();

        Assert.IsTrue(gate.IsOccupied);
    }

    [TestMethod]
    public void OccupyTest_occupied_gate_throws_InvalidOperationException()
    {
        Gate gate = new Gate("A1");
        gate.Occupy();

        Assert.Throws<InvalidOperationException>(() => gate.Occupy());
    }

    [TestMethod]
    public void ReleaseTest_occupied_gate_becomes_free()
    {
        Gate gate = new Gate("A1");
        gate.Occupy();

        gate.Release();

        Assert.IsFalse(gate.IsOccupied);
    }

    [TestMethod]
    public void ReleaseTest_free_gate_throws_InvalidOperationException()
    {
        Gate gate = new Gate("A1");

        Assert.Throws<InvalidOperationException>(() => gate.Release());
    }
}

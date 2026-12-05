using nkast.Aether.Physics2D.Dynamics;

namespace test;

[TestClass]
public sealed class PhysicSimulationTests
{
    [TestMethod]
    public void PhysicSimulation_RigidbodyFallsDownAndHitsFloor()
    {
        Sandbox box = new(10, 10);
        // box.SetPixelMat(0, 2, Mat.Stone);

        var rb = new Rigidbody(1f, 4f, Shapes.StoneBlock(2, 2));
        box.Rigidbodies.Add(rb);

        for (int i = 0; i < 100; i++)
            PhysicSimulation.Step(box, 1 / 60f);

        Assert.AreEqual(1, rb.X, .05f);
        Assert.AreEqual(1, rb.Y, .05f);
    }
}

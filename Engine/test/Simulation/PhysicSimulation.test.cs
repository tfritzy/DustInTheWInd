using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Dynamics;

namespace test;

[TestClass]
public sealed class PhysicSimulationTests
{
    [TestMethod]
    public void PhysicSimulation_RigidbodyFallsDownAndHitsFloor()
    {
        Sandbox box = new(10, 10);

        var rb = new Rigidbody(1f, 4f, Shapes.StoneBlock(2, 2));
        box.Rigidbodies.Add(rb);

        for (int i = 0; i < 100; i++)
            PhysicSimulation.Step(box, 1 / 60f);

        Assert.AreEqual(1, rb.X, .05f);
        Assert.AreEqual(1, rb.Y, .05f);
    }

    [TestMethod]
    public void PhysicSimulation_RigidbodyHitsLeftEdge()
    {
        Sandbox box = new(10, 10);
        box.PhysicsWorld.Gravity = new Vector2(-10f, 0f);

        var rb = new Rigidbody(5f, 5f, Shapes.StoneBlock(2, 2));
        box.Rigidbodies.Add(rb);

        for (int i = 0; i < 100; i++)
            PhysicSimulation.Step(box, 1 / 60f);

        Assert.AreEqual(1, rb.X, .05f);
        Assert.AreEqual(5f, rb.Y, .05f);
    }

    [TestMethod]
    public void PhysicSimulation_RigidbodyHitsRightEdge()
    {
        Sandbox box = new(10, 10);
        box.PhysicsWorld.Gravity = new Vector2(10f, 0f);

        var rb = new Rigidbody(5f, 5f, Shapes.StoneBlock(2, 2));
        box.Rigidbodies.Add(rb);

        for (int i = 0; i < 100; i++)
            PhysicSimulation.Step(box, 1 / 60f);

        Assert.AreEqual(9f, rb.X, .05f);
        Assert.AreEqual(5f, rb.Y, .05f);
    }

    [TestMethod]
    public void PhysicSimulation_RigidbodyHitsTopEdge()
    {
        Sandbox box = new(10, 10);
        box.PhysicsWorld.Gravity = new Vector2(0f, 10f);

        var rb = new Rigidbody(5f, 5f, Shapes.StoneBlock(2, 2));
        box.Rigidbodies.Add(rb);

        for (int i = 0; i < 100; i++)
            PhysicSimulation.Step(box, 1 / 60f);

        Assert.AreEqual(5f, rb.X, .05f);
        Assert.AreEqual(9f, rb.Y, .05f);
    }

    [TestMethod]
    public void PhysicSimulation_RigidbodyCollidesWithChunk()
    {
        Sandbox box = new(10, 10);
        box.SetPixelMat(0, 1, Mat.Stone);

        var rb = new Rigidbody(2f, 4f, Shapes.StoneBlock(3, 3));
        box.Rigidbodies.Add(rb);

        for (int i = 0; i < 1000; i++)
            PhysicSimulation.Step(box, 1 / 60f);

        Assert.AreEqual(4.95f, rb.X, .05f);
        Assert.AreEqual(2, rb.Y, .05f);
    }
}

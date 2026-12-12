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

    [TestMethod]
    public void PhysicSimulation_RigidbodyStamps()
    {
        Sandbox box = new(2, 4);

        var rb = new Rigidbody(1, 3, Shapes.StoneBlock(2, 2));
        box.Rigidbodies.Add(rb);

        Assert.AreEqual(Mat.Air, box.GetPixelMat(0, 3), box.ToString());
        Assert.AreEqual(Mat.Air, box.GetPixelMat(0, 2), box.ToString());
        Assert.AreEqual(Mat.Air, box.GetPixelMat(1, 3), box.ToString());
        Assert.AreEqual(Mat.Air, box.GetPixelMat(1, 2), box.ToString());

        PhysicSimulation.Step(box, 0f);

        Assert.AreEqual(Mat.Stone, box.GetPixelMat(0, 3), box.ToString());
        Assert.AreEqual(Mat.Stone, box.GetPixelMat(0, 2), box.ToString());
        Assert.AreEqual(Mat.Stone, box.GetPixelMat(1, 3), box.ToString());
        Assert.AreEqual(Mat.Stone, box.GetPixelMat(1, 2), box.ToString());

        for (int i = 0; i < 30; i++)
            PhysicSimulation.Step(box, 1 / 30f);

        Assert.AreEqual(Mat.Stone, box.GetPixelMat(0, 0), box.ToString());
        Assert.AreEqual(Mat.Stone, box.GetPixelMat(0, 1), box.ToString());
        Assert.AreEqual(Mat.Stone, box.GetPixelMat(1, 0), box.ToString());
        Assert.AreEqual(Mat.Stone, box.GetPixelMat(1, 1), box.ToString());

        Assert.AreEqual(Mat.Air, box.GetPixelMat(0, 3), box.ToString());
        Assert.AreEqual(Mat.Air, box.GetPixelMat(0, 2), box.ToString());
        Assert.AreEqual(Mat.Air, box.GetPixelMat(1, 3), box.ToString());
        Assert.AreEqual(Mat.Air, box.GetPixelMat(1, 2), box.ToString());
    }

    public void PhysicSimulation_RbSetsProcessedProperly()
    {
        Sandbox box = new(2, 4);

        var rb = new Rigidbody(1, 3, Shapes.StoneBlock(2, 2));
        box.Rigidbodies.Add(rb);

        for (int i = 0; i < 100; i++)
        {
            SandSimulation.Step(box);
            PhysicSimulation.Step(box, 1 / 30f);
            Processed.AssertConsistentProcessed(box);
        }

        Assert.Fail("This shouldn't be passing"):
    }
}

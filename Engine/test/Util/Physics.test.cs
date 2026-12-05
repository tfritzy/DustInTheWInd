namespace test;

[TestClass]
public sealed class PhysicsTests
{
    [TestMethod]
    public void Physics_Triangulates()
    {
        var verts = Physics.TriangulatePixels(Shapes.StoneBlock(2, 2));
        Assert.AreEqual(1, verts.Count);
    }
}

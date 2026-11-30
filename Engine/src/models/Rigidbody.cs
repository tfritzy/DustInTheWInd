using nkast.Aether.Physics2D.Collision.Shapes;
using nkast.Aether.Physics2D.Common.Decomposition;

public class Rigidbody
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public Pixels Pixels { get; private set; }

    public Rigidbody(int x, int y, int w, int h)
    {
        X = x;
        Y = y;
        Pixels = new(w, h);
        var vertices = Triangulate.ConvexPartition(new nkast.Aether.Physics2D.Common.Vertices(), TriangulationAlgorithm.Bayazit);
    }
}
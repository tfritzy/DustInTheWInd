using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Common.Decomposition;

public static class Physics
{
    public static List<Vertices> TriangulatePixels(Pixels pixels)
    {
        Vertices vertices = [];

        for (int y = 0; y < pixels.Height; y++)
        {
            for (int x = 1; x < pixels.Width; x++)
            {
                var m0 = Msk.GetMat(pixels.Data[x - 1, y]);
                var m1 = Msk.GetMat(pixels.Data[x, y]);
                if ((m0 == Mat.Air || m1 == Mat.Air) && m0 != m1)
                {
                    vertices.Add(new Vector2(x, y));
                }
            }
        }

        return Triangulate.ConvexPartition(vertices, TriangulationAlgorithm.Bayazit);
    }
}
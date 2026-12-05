using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Common.Decomposition;

public static class Physics
{
    public static List<Vertices> TriangulatePixels(Pixels pixels)
    {
        HashSet<Vector2> vertices = [];

        var data = pixels.Data;
        for (int x = 1; x < pixels.Width - 1; x++)
        {
            for (int y = 1; y < pixels.Height - 1; y++)
            {
                var mat = Msk.GetMat(pixels.Data[x - 1, y]);
                if (MatProps.IsSolid[(int)mat])
                {
                    var right = (int)Msk.GetMat(data[x + 1, y]);
                    var left = (int)Msk.GetMat(data[x - 1, y]);
                    var up = (int)Msk.GetMat(data[x, y + 1]);
                    var down = (int)Msk.GetMat(data[x, y - 1]);

                    if (!MatProps.IsSolid[right])
                    {
                        vertices.Add(new Vector2(x + 1, y));
                        vertices.Add(new Vector2(x + 1, y + 1));
                    }

                    if (!MatProps.IsSolid[left])
                    {
                        vertices.Add(new Vector2(x, y));
                        vertices.Add(new Vector2(x, y + 1));
                    }

                    if (!MatProps.IsSolid[up])
                    {
                        vertices.Add(new Vector2(x, y + 1));
                        vertices.Add(new Vector2(x + 1, y + 1));
                    }

                    if (!MatProps.IsSolid[down])
                    {
                        vertices.Add(new Vector2(x, y));
                        vertices.Add(new Vector2(x + 1, y));
                    }
                }
            }
        }

        for (int y = 0; y < pixels.Height; y++)
        {
            var left = (int)Msk.GetMat(data[0, y]);
            var right = (int)Msk.GetMat(data[pixels.Width - 1, y]);

            if (MatProps.IsSolid[left])
            {
                vertices.Add(new Vector2(0, y));
                vertices.Add(new Vector2(0, y + 1));
            }

            if (MatProps.IsSolid[right])
            {
                vertices.Add(new Vector2(pixels.Width, y));
                vertices.Add(new Vector2(pixels.Width, y + 1));
            }
        }

        for (int x = 0; x < pixels.Width; x++)
        {
            var top = (int)Msk.GetMat(data[x, pixels.Height - 1]);
            var bottom = (int)Msk.GetMat(data[x, 0]);

            if (MatProps.IsSolid[top])
            {
                vertices.Add(new Vector2(x, pixels.Height));
                vertices.Add(new Vector2(x + 1, pixels.Height));
            }

            if (MatProps.IsSolid[bottom])
            {
                vertices.Add(new Vector2(x, 0));
                vertices.Add(new Vector2(x + 1, 0));
            }
        }

        var finalVerts = new Vertices(vertices);
        for (int i = 0; i < finalVerts.Count; i++)
        {
            var vert = finalVerts[i];
            finalVerts[i] = new Vector2(vert.X - pixels.Width / 2, vert.Y - pixels.Width / 2);
        }

        return Triangulate.ConvexPartition(finalVerts, TriangulationAlgorithm.Earclip);
    }
}
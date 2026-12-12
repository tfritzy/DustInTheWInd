using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Dynamics;
using nkast.Aether.Physics2D.Dynamics.Contacts;

public static class PhysicSimulation
{
    public static void Step(Sandbox sandbox, float deltaTime)
    {
        UpdateChunkColliders(sandbox);
        UpdateRigidbodyColliders(sandbox);

        foreach (var rb in sandbox.Rigidbodies)
        {
            Rotation.StampRigidbody(sandbox, rb, true);
        }

        sandbox.PhysicsWorld.Step(deltaTime);

        foreach (var rb in sandbox.Rigidbodies)
        {
            rb.SyncWithBody();
            Rotation.StampRigidbody(sandbox, rb, false);
        }
    }

    private static void UpdateChunkColliders(Sandbox sandbox)
    {
        for (int x = 0; x < sandbox.Chunks.GetLength(0); x++)
        {
            for (int y = 0; y < sandbox.Chunks.GetLength(1); y++)
            {
                var chunk = sandbox.Chunks[x, y];
                if (chunk.ColliderDirty)
                {
                    if (chunk.Body == null)
                    {
                        chunk.Body = new Body();
                        chunk.Body.BodyType = BodyType.Static;
                        chunk.Body.Position = new Vector2(chunk.WorldX + chunk.Width / 2f, chunk.WorldY + chunk.Height / 2f);
                        sandbox.PhysicsWorld.Add(chunk.Body);
                    }

                    var count = chunk.Body.FixtureList.Count;
                    for (int i = count - 1; i >= 0; i--)
                    {
                        chunk.Body.Remove(chunk.Body.FixtureList[i]);
                    }

                    var vertList = Physics.TriangulatePixels(chunk.Pixels);
                    foreach (Vertices verts in vertList)
                    {
                        if (verts.Count > 1)
                            chunk.Body.CreatePolygon(verts, 1f);
                    }

                    chunk.ColliderDirty = false;
                }
            }
        }
    }

    private static void UpdateRigidbodyColliders(Sandbox sandbox)
    {
        foreach (var rb in sandbox.Rigidbodies)
        {
            if (rb.ColliderDirty)
            {
                if (rb.Body == null)
                {
                    rb.Body = new Body
                    {
                        BodyType = BodyType.Dynamic,
                        Position = new Vector2(rb.X, rb.Y)
                    };
                    sandbox.PhysicsWorld.Add(rb.Body);
                }

                var count = rb.Body.FixtureList.Count;
                for (int i = count - 1; i >= 0; i--)
                {
                    rb.Body.Remove(rb.Body.FixtureList[i]);
                }

                var vertList = Physics.TriangulatePixels(rb.Pixels);
                foreach (Vertices verts in vertList)
                {
                    if (verts.Count > 1)
                        rb.Body.CreatePolygon(verts, 1f);
                }

                rb.ColliderDirty = false;
            }
        }

    }
}
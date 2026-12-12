using System.Text;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Dynamics;

public class Sandbox
{
    public Chunk[,] Chunks;
    public int ChunkSize;
    public List<Rigidbody> Rigidbodies;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int Length => Width * Height;
    public World PhysicsWorld;

    public Sandbox(int width, int height, int chunkSize = 64)
    {
        Rigidbodies = new(128);
        Width = width;
        Height = height;
        ChunkSize = chunkSize;
        PhysicsWorld = new();
        InitPhysicsWorld();

        int cWidth = width / chunkSize + (width % chunkSize > 0 ? 1 : 0);
        int cHeight = height / chunkSize + (height % chunkSize > 0 ? 1 : 0);
        Chunks = new Chunk[cWidth, cHeight];
        for (int x = 0; x < cWidth; x++)
        {
            for (int y = 0; y < cHeight; y++)
            {
                Chunks[x, y] = new(x, y, chunkSize, chunkSize);
            }
        }
    }

    public Chunk GetChunkForPixel(int pixelX, int pixelY)
    {
        return Chunks[pixelX / ChunkSize, pixelY / ChunkSize];
    }

    public void SetPixel(int x, int y, uint value)
    {
        var chunk = Chunks[x / ChunkSize, y / ChunkSize];
        chunk.Pixels.Data[x - chunk.WorldX, y - chunk.WorldY] = value;
    }

    public void SetPixelMat(int x, int y, Mat mat)
    {
        SetPixel(x, y, Msk.SetMaterial(0, mat));
    }

    public uint GetPixel(int x, int y)
    {
        var chunk = Chunks[x / ChunkSize, y / ChunkSize];
        return chunk.Pixels.Data[x - chunk.WorldX, y - chunk.WorldY];
    }

    public Mat GetPixelMat(int x, int y)
    {
        return Msk.GetMat(GetPixel(x, y));
    }

    public bool IsRigidbody(int x, int y)
    {
        return Msk.GetRigidbody(GetPixel(x, y));
    }

    public override string ToString()
    {
        StringBuilder sb = new();
        for (int y = Height - 1; y >= 0; y--)
        {
            sb.Append('\n');
            for (int x = 0; x < Width; x++)
            {
                sb.Append(GetPixel(x, y).ToString()[0]);
                sb.Append(' ');
            }
        }

        return sb.ToString();
    }

    private void InitPhysicsWorld()
    {
        var bottomCollider = new Body
        {
            BodyType = BodyType.Static,
            Position = new Vector2(Width / 2f, -5f)
        };
        bottomCollider.CreateRectangle(Width, 10, 1f, Vector2.Zero);
        PhysicsWorld.Add(bottomCollider);

        var topCollider = new Body
        {
            BodyType = BodyType.Static,
            Position = new Vector2(Width / 2f, Height + 5f)
        };
        topCollider.CreateRectangle(Width, 10, 1f, Vector2.Zero);
        PhysicsWorld.Add(topCollider);

        var leftCollider = new Body
        {
            BodyType = BodyType.Static,
            Position = new Vector2(-5f, Height / 2)
        };
        leftCollider.CreateRectangle(10f, Height, 1f, Vector2.Zero);
        PhysicsWorld.Add(leftCollider);

        var rightCollider = new Body
        {
            BodyType = BodyType.Static,
            Position = new Vector2(Width + 5f, Height / 2)
        };
        rightCollider.CreateRectangle(10f, Height, 1f, Vector2.Zero);
        PhysicsWorld.Add(rightCollider);

    }
}
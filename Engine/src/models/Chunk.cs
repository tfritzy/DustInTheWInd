using nkast.Aether.Physics2D.Dynamics;

public class Chunk(int x, int y, int w, int h)
{
    public readonly int X = x;
    public readonly int Y = y;
    public readonly int WorldX = x * w;
    public readonly int WorldY = y * h;
    public readonly int Width = w;
    public readonly int Height = h;
    public readonly int Length = w * h;
    public bool Dirty = true;
    public bool ColliderDirty = true;
    public Pixels Pixels = new(w, h);
    public Body? Body;
}
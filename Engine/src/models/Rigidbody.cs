using nkast.Aether.Physics2D.Common.Decomposition;
using nkast.Aether.Physics2D.Dynamics;
using nkast.Aether.Physics2D.Common;

public class Rigidbody
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int GridX => (int)MathF.Floor(X);
    public int GridY => (int)MathF.Floor(Y);
    public float Rot { get; private set; }
    public Pixels Pixels { get; private set; }
    public bool ColliderDirty = true;
    public Body? Body;
    public Vector2 BottomLeft => new(GridX - Pixels.Width / 2f, GridY - Pixels.Height / 2f);
    public Vector2 BottomRight => new(GridX + Pixels.Width / 2f, GridY - Pixels.Height / 2f);
    public Vector2 TopLeft => new(GridX - Pixels.Width / 2f, GridY + Pixels.Height / 2f);
    public Vector2 TopRight => new(GridX + Pixels.Width / 2f, GridY + Pixels.Height / 2f);
    public Vector2[] Corners => [BottomLeft, TopLeft, TopRight, BottomRight];

    public Rigidbody(float x, float y, Pixels pixels, float rot = 0f)
    {
        X = x;
        Y = y;
        Rot = rot;
        Pixels = pixels;
    }

    public void SyncWithBody()
    {
        if (Body != null)
        {
            X = Body.Position.X;
            Y = Body.Position.Y;
            Rot = Body.Rotation;
        }
    }
}
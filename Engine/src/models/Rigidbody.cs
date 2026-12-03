using nkast.Aether.Physics2D.Common.Decomposition;
using nkast.Aether.Physics2D.Dynamics;

public class Rigidbody
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public float Rot { get; private set; }
    public Pixels Pixels { get; private set; }
    public bool ColliderDirty = true;
    public Body? Body;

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
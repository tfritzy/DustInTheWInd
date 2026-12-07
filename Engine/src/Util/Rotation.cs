using System.Security.Cryptography.X509Certificates;
using nkast.Aether.Physics2D.Common;

public static class Rotation
{
    public static void StampRigidbody(Sandbox sandbox, Rigidbody rb)
    {
        var minX = int.MaxValue;
        var minY = int.MaxValue;
        var maxX = int.MinValue;
        var maxY = int.MinValue;

        var corners = rb.Corners;
        for (int i = 0; i < corners.Length; i++)
        {
            var c = RotatePixel(corners[i], rb.Rot);

            if (c.X < minX) minX = (int)Math.Floor(c.X);
            if (c.X > maxX) maxX = (int)Math.Ceiling(c.X);
            if (c.Y < minY) minY = (int)Math.Floor(c.Y);
            if (c.Y > maxY) maxY = (int)Math.Ceiling(c.Y);
        }
    }

    public static Vector2 RotatePixel(Vector2 pos, float angle)
    {
        var p = new Vector2(pos.X, pos.Y);

        float s = MathF.Sin(angle);
        float c = MathF.Cos(angle);

        // translate point back to origin:
        p.X -= pos.X;
        p.Y -= pos.Y;

        // rotate point
        float xnew = p.X * c - p.Y * s;
        float ynew = p.X * s + p.Y * c;

        // translate point back:
        p.X = xnew + pos.X;
        p.Y = ynew + pos.Y;

        return p;
    }
}
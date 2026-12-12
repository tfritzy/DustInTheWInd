using System.Security.Cryptography.X509Certificates;
using nkast.Aether.Physics2D.Common;

public static class Rotation
{
    private static Vector2[] CornerBuffer = new Vector2[4];

    public static void StampRigidbody(Sandbox sandbox, Rigidbody rb, bool shouldRemove)
    {
        var minX = int.MaxValue;
        var minY = int.MaxValue;
        var maxX = int.MinValue;
        var maxY = int.MinValue;

        CornerBuffer[0] = rb.TopLeft;
        CornerBuffer[1] = rb.TopRight;
        CornerBuffer[2] = rb.BottomRight;
        CornerBuffer[3] = rb.BottomLeft;

        for (int i = 0; i < CornerBuffer.Length; i++)
        {
            var c = RotatePixel(CornerBuffer[i], rb.Rot);

            if (c.X < minX) minX = (int)Math.Floor(c.X);
            if (c.X > maxX) maxX = (int)Math.Ceiling(c.X);
            if (c.Y < minY) minY = (int)Math.Floor(c.Y);
            if (c.Y > maxY) maxY = (int)Math.Ceiling(c.Y);
        }

        var rbPixels = rb.Pixels;
        var targetProcessed = Msk.GetProcessed(sandbox.GetPixel(0, 0));
        for (int x = minX; x < maxX; x++)
        {
            for (int y = minY; y < maxY; y++)
            {
                var originPixel = RotatePixel(new Vector2(x, y), -rb.Rot);
                var bl = rb.BottomLeft;
                originPixel.X -= bl.X;
                originPixel.Y -= bl.Y;
                var oX = (int)originPixel.X;
                var oY = (int)originPixel.Y;

                if (originPixel.X < 0 || originPixel.Y < 0)
                    continue;
                if (originPixel.X >= rbPixels.Width || originPixel.Y >= rbPixels.Height)
                    continue;

                if (!shouldRemove)
                    sandbox.SetPixel(x, y, Msk.SetRigidbody(rbPixels.Data[oX, oY], true));
                else if (sandbox.IsRigidbody(x, y))
                    sandbox.SetPixel(x, y, 0);
            }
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
public static class Shapes
{
    public static Pixels StoneBlock(int w, int h)
    {
        Pixels p = new(w, h);
        var stone = Msk.SetMaterial(0, Mat.Stone);
        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                p.Data[x, y] = stone;
            }
        }

        return p;
    }
}
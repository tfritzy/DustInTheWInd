public static class Processed
{
    public static void AssertConsistentProcessed(Sandbox sandbox)
    {
        var processed = Msk.GetProcessed(sandbox.GetPixel(0, 0));
        for (int x = 0; x < sandbox.Width; x++)
        {
            for (int y = 0; y < sandbox.Height; y++)
            {
                Assert.AreEqual(processed, Msk.GetProcessed(sandbox.GetPixel(x, y)), $"Processed of {x}, {y} not matching processed: {processed}");
            }
        }
    }
}
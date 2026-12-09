public static class Msk
{
    // T = Type
    // X = X velocity
    // Y = Y velocity
    // L = Life
    // R = Reserved
    // B = Is rigidboy
    // P = Processed;
    // 0b_TTTTTTTT_XXXXXXYY_YYYYLLLL_RRRRRRBP

    public const int MATERIAL_OFFSET = 24;
    public const int MATERIAL_BITS = 8;
    public const uint MAT_MASK = 0b_00000000_11111111_11111111_11111111;

    public const uint PROCESSED_MASK = 0b_11111111_11111111_11111111_11111110;
    public const uint PROCESSED_MASK_OP = ~PROCESSED_MASK;

    public const uint RIGIDBODY_MASK = 0b_11111111_11111111_11111111_11111101;
    public const uint RIGIDBODY_MASK_OP = ~RIGIDBODY_MASK;

    public static Mat GetMat(uint val) => (Mat)(val >> MATERIAL_OFFSET);
    public static uint SetMaterial(uint val, Mat material)
    {
        val &= MAT_MASK;
        uint source = (uint)material << MATERIAL_OFFSET;
        return val | source;
    }

    public static bool GetProcessed(uint val) => (val & PROCESSED_MASK_OP) > 0;
    public static uint SetProcessed(uint val, bool processed) => processed ? val | PROCESSED_MASK_OP : val & PROCESSED_MASK;
    public static uint ToggleProcessed(uint val) => val ^ 1u;

    public static bool GetRigidbody(uint val) => (val & RIGIDBODY_MASK_OP) > 0;
    public static uint SetRigidbody(uint val, bool rigidbody) => rigidbody ? val | RIGIDBODY_MASK_OP : val & RIGIDBODY_MASK;
    public static uint ToggleRigidbody(uint val) => val ^ 1u;
}
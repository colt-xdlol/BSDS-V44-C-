namespace BSDS;

public static class CppDefs
{
    public static uint Rotr32(uint value, int count) =>
        (value >> count) | (value << (32 - count));

    public static int Ror4(int value, int count) =>
        unchecked((int)Rotr32(unchecked((uint)value), count));
}

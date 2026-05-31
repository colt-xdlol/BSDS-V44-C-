namespace BSDS;

public class ChecksumEncoder
{
    public int Checksum { get; set; }
    public int Checksum2 { get; set; }
    public bool ChecksumEnabled { get; set; } = true;

    public void Destruct()
    {
        Checksum = 0;
        Checksum2 = 0;
        ChecksumEnabled = true;
    }

    public void EnableCheckSum(bool state)
    {
        if (!ChecksumEnabled || state)
        {
            if (!ChecksumEnabled && state)
                Checksum = Checksum2;
            ChecksumEnabled = state;
        }
        else
        {
            Checksum2 = Checksum;
            ChecksumEnabled = false;
        }
    }

    public int GetCheckSum() => !ChecksumEnabled ? Checksum2 : Checksum;

    public static bool IsByteStream() => false;
    public static bool IsCheckSumOnlyMode() => true;

    public void ResetCheckSum() => Checksum = 0;

    public void WriteBoolean(bool value)
    {
        var integer = value ? 13 : 7;
        Checksum = integer + CppDefs.Ror4(Checksum, 31);
    }

    public void WriteByte(int value) =>
        Checksum = CppDefs.Ror4(Checksum, 31) + value + 11;

    public void WriteBytes(byte[]? value, int length)
    {
        Checksum = CppDefs.Ror4(Checksum, 31);
    }

    public void WriteInt8(int value) =>
        Checksum = CppDefs.Ror4(Checksum, 31) + value + 11;

    public void WriteInt16(int value) =>
        Checksum = CppDefs.Ror4(Checksum, 31) + value + 19;

    public void WriteInt24(int value) =>
        Checksum = (value & 0xFFFFFF) + CppDefs.Ror4(Checksum, 31) + value + 21;

    public void WriteInt(int value) =>
        Checksum = CppDefs.Ror4(Checksum, 31) + value + 9;

    public void WriteLongLong(long logicLong)
    {
        var high = Logic.LogicLong.GetHigherInt(logicLong);
        var low = Logic.LogicLong.GetLowerInt(logicLong);
        Checksum = low + CppDefs.Ror4(high + CppDefs.Ror4(Checksum, 31) + 67, 31) + 91;
    }

    public void WriteShort(int value) =>
        Checksum = CppDefs.Ror4(Checksum, 31) + value + 19;

    public void WriteString(string? value)
    {
        var checksum = CppDefs.Ror4(Checksum, 31);
        Checksum = value is not null ? checksum + value.Length + 28 : checksum + 27;
    }

    public void WriteStringReference(string value) =>
        Checksum = value.Length + CppDefs.Ror4(Checksum, 31) + 38;

    public void WriteVInt(int value) =>
        Checksum = value + CppDefs.Ror4(Checksum, 31) + 33;

    public void WriteVLong(int high, int low) =>
        Checksum = low + CppDefs.Ror4(high + CppDefs.Ror4(Checksum, 31) + 65, 31) + 88;
}

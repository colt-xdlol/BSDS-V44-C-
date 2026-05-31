namespace BSDS.Logic;

public sealed class LogicLong
{
    public int High { get; set; }
    public int Low { get; set; }

    public LogicLong() { }

    public LogicLong(int high, int low)
    {
        High = high;
        Low = low;
    }

    public static LogicLong Clone(LogicLong logicLong) => new(logicLong.High, logicLong.Low);

    public void Decode(ByteStream bytestream)
    {
        High = bytestream.ReadInt();
        Low = bytestream.ReadInt();
    }

    public void Encode(ByteStream bytestream)
    {
        bytestream.WriteInt(High);
        bytestream.WriteInt(Low);
    }

    public bool Equals(LogicLong? logicLong) =>
        logicLong is not null && Low == logicLong.Low && High == logicLong.High;

    public static int GetHigherInt(long longlong) => (int)(longlong >> 32);

    public int GetHigherInt() => High;

    public static int GetLowerInt(long longlong)
    {
        var result = (int)(longlong & 0x7FFFFFFF);
        if (longlong < 0)
            return (int)(longlong | 0x80000000L);
        return result;
    }

    public int GetLowerInt() => Low;

    public long GetLong()
    {
        var result = (long)Low;
        if (result >> 31 == -1)
            return result | 0x80000000L;
        return result;
    }

    public bool GreaterThan(LogicLong? logicLong)
    {
        if (logicLong is null) return false;
        if (High > logicLong.High) return true;
        if (High == logicLong.High) return Low > logicLong.Low;
        return false;
    }

    public int HashCode() => 31 * High + Low;

    public bool IsZero() => Low == 0 && High == 0;

    public void Set(int low, int high)
    {
        var lowerInt = low & 0x7FFFFFFF;
        if (low < 0)
            lowerInt = low | unchecked((int)0x80000000);
        High = (int)((uint)high >> 32);
        Low = lowerInt;
    }

    public static long ToLong(int high, int low)
    {
        var lowerInt = low & 0x7FFFFFFF;
        if (low < 0)
            lowerInt = low | unchecked((int)0x80000000);
        return lowerInt | ((long)high << 32);
    }
}

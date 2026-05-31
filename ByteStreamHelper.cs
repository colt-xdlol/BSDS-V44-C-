using System.IO.Compression;
using BSDS.Logic;

namespace BSDS;

public static class ByteStreamHelper
{
    public static int[]? ReadDataReference(ByteStream stream)
    {
        var high = stream.ReadVInt();
        if (high == 0) return null;
        return [high, stream.ReadVInt()];
    }

    public static void WriteDataReference(ByteStream stream, int high = 0, int low = -1)
    {
        stream.WriteVInt(high);
        if (high != 0)
            stream.WriteVInt(low);
    }

    public static int[] DecodeIntList(ByteStream stream)
    {
        var length = stream.ReadVInt();
        var intList = new int[length];
        for (var i = 0; i < length; i++)
            intList[i] = stream.ReadVInt();
        return intList;
    }

    public static void EncodeIntList(ByteStream stream, IEnumerable<int> intList)
    {
        var list = intList.ToArray();
        stream.WriteVInt(list.Length);
        foreach (var i in list)
            stream.WriteVInt(i);
    }

    public static LogicLong DecodeLogicLong(ByteStream stream, LogicLong? logicLong = null)
    {
        logicLong ??= new LogicLong(0, 0);
        logicLong.High = stream.ReadVInt();
        logicLong.Low = stream.ReadVInt();
        return logicLong;
    }

    public static void EncodeLogicLong(ByteStream stream, LogicLong? logicLong)
    {
        logicLong ??= new LogicLong(0, 0);
        stream.WriteVInt(logicLong.GetHigherInt());
        stream.WriteVInt(logicLong.GetLowerInt());
    }

    public static List<LogicLong> DecodeLogicLongList(ByteStream stream)
    {
        var length = stream.ReadVInt();
        var list = new List<LogicLong>(length);
        for (var i = 0; i < length; i++)
            list.Add(new LogicLong(stream.ReadVInt(), stream.ReadVInt()));
        return list;
    }

    public static void EncodeLogicLongList(ByteStream stream, IEnumerable<LogicLong> logicLongList)
    {
        var list = logicLongList.ToArray();
        stream.WriteVInt(list.Length);
        foreach (var logicLong in list)
        {
            stream.WriteVInt(logicLong.GetHigherInt());
            stream.WriteVInt(logicLong.GetLowerInt());
        }
    }

    public static byte[] Decompress(ByteStream stream)
    {
        var dataLength = stream.ReadInt();
        stream.ReadIntLittleEndian();
        return ZlibDecompress(stream.ReadBytes(dataLength - 4));
    }

    public static void WriteCompressedString(ByteStream stream, byte[] data)
    {
        stream.BitOffset = 0;
        var compressed = ZlibCompress(data);
        stream.WriteInt(compressed.Length + 4);
        stream.WriteIntLittleEndian(data.Length);
        stream.AppendBytes(compressed);
    }

    public static byte[] ReadCompressedString(ByteStream stream) => Decompress(stream);

    private static byte[] ZlibCompress(byte[] data)
    {
        using var output = new MemoryStream();
        using (var zlib = new ZLibStream(output, CompressionLevel.Optimal, leaveOpen: true))
            zlib.Write(data);
        return output.ToArray();
    }

    private static byte[] ZlibDecompress(byte[] data)
    {
        using var input = new MemoryStream(data);
        using var zlib = new ZLibStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        zlib.CopyTo(output);
        return output.ToArray();
    }
}

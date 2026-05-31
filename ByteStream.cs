using BSDS.Logic;

namespace BSDS;

public class ByteStream : ChecksumEncoder
{
    private readonly List<byte> _buffer;

    public byte[] MessagePayload
    {
        get => _buffer.ToArray();
        set
        {
            _buffer.Clear();
            _buffer.AddRange(value);
            Length = _buffer.Count;
            Offset = 0;
        }
    }

    public int BitOffset { get; set; }
    public int Offset { get; set; }
    public int Length { get; set; }

    public ByteStream(byte[] messageBuffer)
    {
        _buffer = new List<byte>(messageBuffer);
        Length = messageBuffer.Length;
    }

    public ByteStream() : this([]) { }

    public void AppendBytes(byte[] bytes) => _buffer.AddRange(bytes);

    public void Clear(int length)
    {
        _buffer.Clear();
        BitOffset = 0;
        Offset = 0;
    }

    public void Destroy()
    {
        _buffer.Clear();
        BitOffset = 0;
        Offset = 0;
        Length = 0;
    }

    public bool IsAtEnd() => _buffer.Count <= Offset;

    public static bool IsByteStreamType() => true;
    public new static bool IsCheckSumOnlyMode() => false;

    public bool ReadBoolean()
    {
        var bitoffset = BitOffset;
        var offset = Offset + ((8 - bitoffset) >> 3);
        Offset = offset;
        BitOffset = (bitoffset + 1) & 7;
        return (1 << (bitoffset & 31) & _buffer[offset - 1]) != 0;
    }

    public int ReadByte()
    {
        BitOffset = 0;
        var result = _buffer[Offset];
        Offset += 1;
        return result;
    }

    public byte[] ReadBytes(int length, int max = 1000)
    {
        BitOffset = 0;
        if ((length & unchecked((int)0x80000000)) != 0)
        {
            if (length != -1)
                Debugger.Warning("Negative readBytes length encountered.");
        }
        else if (length <= max)
        {
            var result = _buffer.Skip(Offset).Take(length).ToArray();
            Offset += length;
            return result;
        }
        else
        {
            Debugger.Warning($"readBytes too long array, max {max}");
        }
        return [];
    }

    public int ReadInt8()
    {
        BitOffset = 0;
        var result = _buffer[Offset];
        Offset += 1;
        return result;
    }

    public int ReadInt16()
    {
        BitOffset = 0;
        var result = (_buffer[Offset] << 8) + _buffer[Offset + 1];
        Offset += 2;
        return result;
    }

    public int ReadInt24()
    {
        BitOffset = 0;
        var result = (_buffer[Offset] << 16) + (_buffer[Offset + 1] << 8) + _buffer[Offset + 2];
        Offset += 3;
        return result;
    }

    public int ReadInt()
    {
        BitOffset = 0;
        var result = (_buffer[Offset] << 24) + (_buffer[Offset + 1] << 16) +
                     (_buffer[Offset + 2] << 8) + _buffer[Offset + 3];
        Offset += 4;
        return result;
    }

    public int ReadIntLittleEndian()
    {
        BitOffset = 0;
        var result = _buffer[Offset] + (_buffer[Offset + 1] << 8) +
                     (_buffer[Offset + 2] << 16) + (_buffer[Offset + 3] << 24);
        Offset += 4;
        return result;
    }

    public int[] ReadLong(LogicLong? logicLong = null)
    {
        logicLong ??= new LogicLong(0, 0);
        logicLong.Decode(this);
        return [logicLong.High, logicLong.Low];
    }

    public long ReadLongLong()
    {
        BitOffset = 0;
        var high = ReadInt();
        var low = ReadInt();
        return LogicLong.ToLong(high, low);
    }

    public int ReadShort() => ReadInt16();

    public string ReadString(int max = 900000)
    {
        BitOffset = 0;
        var length = ReadInt();
        if (length <= -1)
        {
            if (length != -1)
                Debugger.Warning("Negative String length encountered.");
            return string.Empty;
        }
        if (length > max)
        {
            Debugger.Warning($"Too long String encountered, length {length}, max {max}");
            return string.Empty;
        }
        var result = System.Text.Encoding.UTF8.GetString(_buffer.Skip(Offset).Take(length).ToArray());
        Offset += length;
        return result;
    }

    public int ReadVInt()
    {
        var offset = Offset;
        BitOffset = 0;
        var v4 = offset + 1;
        Offset = offset + 1;
        var result = _buffer[offset] & 0x3F;
        if ((_buffer[offset] & 0x40) != 0)
        {
            if ((_buffer[offset] & 0x80) != 0)
            {
                Offset = offset + 2;
                var v7 = _buffer[v4];
                var v8 = result & 0xFFFFE03F | ((v7 & 0x7F) << 6);
                if ((v7 & 0x80) != 0)
                {
                    Offset = offset + 3;
                    var v9 = v8 & 0xFFF01FFF | ((_buffer[offset + 2] & 0x7F) << 13);
                    if ((_buffer[offset + 2] & 0x80) != 0)
                    {
                        Offset = offset + 4;
                        var v10 = v9 & 0xF80FFFFF | ((_buffer[offset + 3] & 0x7F) << 20);
                        if ((_buffer[offset + 3] & 0x80) != 0)
                        {
                            Offset = offset + 5;
                            return unchecked((int)(v10 & 0x7FFFFFF | (_buffer[offset + 4] << 27) | 0x80000000));
                        }
                        return unchecked((int)(v10 | 0xF8000000));
                    }
                    return unchecked((int)(v9 | 0xFFF00000));
                }
                return unchecked((int)(v8 | 0xFFFFE000));
            }
            return unchecked((int)(_buffer[offset] | 0xFFFFFFC0));
        }
        if ((_buffer[offset] & 0x80) != 0)
        {
            Offset = offset + 2;
            var v6 = _buffer[v4];
            result = unchecked((int)(result & 0xFFFFE03F | ((v6 & 0x7F) << 6)));
            if ((v6 & 0x80) != 0)
            {
                Offset = offset + 3;
                result = unchecked((int)(result & 0xFFF01FFF | ((_buffer[offset + 2] & 0x7F) << 13)));
                if ((_buffer[offset + 2] & 0x80) != 0)
                {
                    Offset = offset + 4;
                    result = unchecked((int)(result & 0xF80FFFFF | ((_buffer[offset + 3] & 0x7F) << 20)));
                    if ((_buffer[offset + 3] & 0x80) != 0)
                    {
                        Offset = offset + 5;
                        return unchecked((int)(result & 0x7FFFFFF | (_buffer[offset + 4] << 27)));
                    }
                }
            }
        }
        return result;
    }

    public int[] ReadVLong() => [ReadVInt(), ReadVInt()];

    public void WriteBoolean(bool value) => WriteBooleanValue(value ? 1 : 0);

    public void WriteBooleanValue(int value)
    {
        base.WriteBoolean(value != 0);
        if (BitOffset == 0)
        {
            _buffer.Add(0);
            Offset += 1;
        }
        if ((value & 1) != 0)
            _buffer[Offset - 1] = (byte)(_buffer[Offset - 1] | (1 << (BitOffset & 31)));
        BitOffset = (BitOffset + 1) & 7;
    }

    public void WriteByte(int value)
    {
        base.WriteByte(value);
        BitOffset = 0;
        _buffer.Add((byte)(value & 0xFF));
        Offset += 1;
    }

    public void WriteBytes(byte[]? value, int length)
    {
        base.WriteBytes(value, length);
        BitOffset = 0;
        if (value is not null)
        {
            WriteIntToByteArray(length);
            _buffer.AddRange(value);
            Offset += length;
        }
        else
        {
            WriteIntToByteArray(-1);
        }
    }

    public void WriteInt8(int value)
    {
        base.WriteInt(value);
        BitOffset = 0;
        _buffer.Add((byte)(value & 0xFF));
        Offset += 1;
    }

    public void WriteInt16(int value)
    {
        base.WriteInt(value);
        BitOffset = 0;
        _buffer.Add((byte)((value >> 8) & 0xFF));
        _buffer.Add((byte)(value & 0xFF));
        Offset += 2;
    }

    public void WriteInt24(int value)
    {
        base.WriteInt(value);
        BitOffset = 0;
        _buffer.Add((byte)((value >> 16) & 0xFF));
        _buffer.Add((byte)((value >> 8) & 0xFF));
        _buffer.Add((byte)(value & 0xFF));
        Offset += 3;
    }

    public void WriteInt(int value)
    {
        base.WriteInt(value);
        WriteIntToByteArray(value);
    }

    public void WriteIntLittleEndian(int value)
    {
        BitOffset = 0;
        _buffer.Add((byte)(value & 0xFF));
        _buffer.Add((byte)((value >> 8) & 0xFF));
        _buffer.Add((byte)((value >> 16) & 0xFF));
        _buffer.Add((byte)((value >> 24) & 0xFF));
        Offset += 4;
    }

    public void WriteIntToByteArray(int value)
    {
        BitOffset = 0;
        _buffer.Add((byte)((value >> 24) & 0xFF));
        _buffer.Add((byte)((value >> 16) & 0xFF));
        _buffer.Add((byte)((value >> 8) & 0xFF));
        _buffer.Add((byte)(value & 0xFF));
        Offset += 4;
    }

    public void WriteLongLong(long longlong)
    {
        base.WriteLongLong(longlong);
        BitOffset = 0;
        WriteIntToByteArray(LogicLong.GetHigherInt(longlong));
        WriteIntToByteArray(LogicLong.GetLowerInt(longlong));
    }

    public void WriteLong(int high, int low)
    {
        WriteIntToByteArray(high);
        WriteIntToByteArray(low);
    }

    public void WriteShort(int value) => WriteInt16(value);

    public void WriteString(string? value = null)
    {
        base.WriteString(value);
        BitOffset = 0;
        if (value is not null)
        {
            var strBytes = LogicStringUtil.GetBytes(value);
            var strLength = LogicStringUtil.GetByteLength(strBytes);
            if (strLength < 900001)
            {
                WriteIntToByteArray(strLength);
                _buffer.AddRange(strBytes);
                Offset += strLength;
            }
            else
            {
                Debugger.Warning($"ByteStream::writeString invalid string length {strLength}");
                WriteIntToByteArray(-1);
            }
        }
        else
        {
            WriteIntToByteArray(-1);
        }
    }

    public void WriteStringReference(string value)
    {
        base.WriteStringReference(value);
        BitOffset = 0;
        var strBytes = LogicStringUtil.GetBytes(value);
        var strLength = LogicStringUtil.GetByteLength(strBytes);
        if (strLength < 900001)
        {
            WriteIntToByteArray(strLength);
            _buffer.AddRange(strBytes);
            Offset += strLength;
        }
        else
        {
            Debugger.Warning($"ByteStream::writeString invalid string length {strLength}");
            WriteIntToByteArray(-1);
        }
    }

    public void WriteVInt(int data)
    {
        BitOffset = 0;
        var final = new List<byte>();
        if ((data & 2147483648) != 0)
        {
            if (data >= -63)
            {
                final.Add((byte)(data & 0x3F | 0x40));
                Offset += 1;
            }
            else if (data >= -8191)
            {
                final.Add((byte)(data & 0x3F | 0xC0));
                final.Add((byte)((data >> 6) & 0x7F));
                Offset += 2;
            }
            else if (data >= -1048575)
            {
                final.Add((byte)(data & 0x3F | 0xC0));
                final.Add((byte)((data >> 6) & 0x7F | 0x80));
                final.Add((byte)((data >> 13) & 0x7F));
                Offset += 3;
            }
            else if (data >= -134217727)
            {
                final.Add((byte)(data & 0x3F | 0xC0));
                final.Add((byte)((data >> 6) & 0x7F | 0x80));
                final.Add((byte)((data >> 13) & 0x7F | 0x80));
                final.Add((byte)((data >> 20) & 0x7F));
                Offset += 4;
            }
            else
            {
                final.Add((byte)(data & 0x3F | 0xC0));
                final.Add((byte)((data >> 6) & 0x7F | 0x80));
                final.Add((byte)((data >> 13) & 0x7F | 0x80));
                final.Add((byte)((data >> 20) & 0x7F | 0x80));
                final.Add((byte)((data >> 27) & 0xF));
                Offset += 5;
            }
        }
        else
        {
            if (data <= 63)
            {
                final.Add((byte)(data & 0x3F));
                Offset += 1;
            }
            else if (data <= 8191)
            {
                final.Add((byte)(data & 0x3F | 0x80));
                final.Add((byte)((data >> 6) & 0x7F));
                Offset += 2;
            }
            else if (data <= 1048575)
            {
                final.Add((byte)(data & 0x3F | 0x80));
                final.Add((byte)((data >> 6) & 0x7F | 0x80));
                final.Add((byte)((data >> 13) & 0x7F));
                Offset += 3;
            }
            else if (data <= 134217727)
            {
                final.Add((byte)(data & 0x3F | 0x80));
                final.Add((byte)((data >> 6) & 0x7F | 0x80));
                final.Add((byte)((data >> 13) & 0x7F | 0x80));
                final.Add((byte)((data >> 20) & 0x7F));
                Offset += 4;
            }
            else
            {
                final.Add((byte)(data & 0x3F | 0x80));
                final.Add((byte)((data >> 6) & 0x7F | 0x80));
                final.Add((byte)((data >> 13) & 0x7F | 0x80));
                final.Add((byte)((data >> 20) & 0x7F | 0x80));
                final.Add((byte)((data >> 27) & 0xF));
                Offset += 5;
            }
        }
        _buffer.AddRange(final);
    }

    public void WriteVLong(int high, int low)
    {
        base.WriteVLong(high, low);
        BitOffset = 0;
        WriteVInt(high);
        WriteVInt(low);
    }

    public void WriteCompressedString(byte[] data) => ByteStreamHelper.WriteCompressedString(this, data);

    public byte[] ReadCompressedString() => ByteStreamHelper.ReadCompressedString(this);

    public int[]? ReadDataReference() => ByteStreamHelper.ReadDataReference(this);

    public void WriteDataReference(int high = 0, int low = -1) =>
        ByteStreamHelper.WriteDataReference(this, high, low);

    public int[] DecodeIntList() => ByteStreamHelper.DecodeIntList(this);

    public void EncodeIntList(IEnumerable<int> intList) => ByteStreamHelper.EncodeIntList(this, intList);

    public LogicLong DecodeLogicLong(LogicLong? logicLong = null) =>
        ByteStreamHelper.DecodeLogicLong(this, logicLong);

    public void EncodeLogicLong(LogicLong logicLong) => ByteStreamHelper.EncodeLogicLong(this, logicLong);

    public List<LogicLong> DecodeLogicLongList() => ByteStreamHelper.DecodeLogicLongList(this);

    public void EncodeLogicLongList(IEnumerable<LogicLong> logicLongList) =>
        ByteStreamHelper.EncodeLogicLongList(this, logicLongList);
}

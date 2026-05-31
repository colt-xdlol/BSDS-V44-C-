using System.Buffers.Binary;
using System.Net.Sockets;
using BSDS.Logic;
using BSDS.Packets;

namespace BSDS;

public static class Messaging
{
    public static void WriteHeader(PiranhaMessage message, int payloadLen)
    {
        Span<byte> typeBytes = stackalloc byte[2];
        BinaryPrimitives.WriteInt16BigEndian(typeBytes, (short)message.GetMessageType());
        message.MessageBuffer.AddRange(typeBytes.ToArray());
        message.MessageBuffer.Add((byte)((payloadLen >> 16) & 0xFF));
        message.MessageBuffer.Add((byte)((payloadLen >> 8) & 0xFF));
        message.MessageBuffer.Add((byte)(payloadLen & 0xFF));
        Span<byte> versionBytes = stackalloc byte[2];
        BinaryPrimitives.WriteInt16BigEndian(versionBytes, (short)message.MessageVersion);
        message.MessageBuffer.AddRange(versionBytes.ToArray());
    }

    public static (int MessageType, int PayloadLength) ReadHeader(byte[] headerBytes)
    {
        var messageType = BinaryPrimitives.ReadInt16BigEndian(headerBytes.AsSpan(0, 2));
        var payloadLength = (headerBytes[2] << 16) | (headerBytes[3] << 8) | headerBytes[4];
        return (messageType, payloadLength);
    }

    public static void SendMessage(int messageType, Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        var message = LogicLaserMessageFactory.CreateMessageByType(messageType, []);
        if (message is null) return;

        if (player is not null)
            message.Encode(fields, player);
        else
            message.Encode(fields);

        WriteHeader(message, message.MessagePayload.Length);
        message.MessageBuffer.AddRange(message.MessagePayload);

        try
        {
            if (fields.TryGetValue("Socket", out var socketObj) && socketObj is NetworkStream stream)
                stream.Write(message.MessageBuffer.ToArray());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }
}

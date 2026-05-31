namespace BSDS.Packets.Server.Authentification;

public sealed class ServerHelloMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 20100;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteInt(24);
        for (var i = 0; i < 24; i++)
            WriteByte(i);
    }

    public override Dictionary<string, object?> Decode() => new();
}

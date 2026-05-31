namespace BSDS.Packets.Server.Socket;

public sealed class KeepAliveServerMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 20108;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }
    public override Dictionary<string, object?> Decode() => new();
}

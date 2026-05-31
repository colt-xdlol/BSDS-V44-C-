namespace BSDS.Packets.Client.Socket;

public sealed class KeepAliveMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 10108;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }
    public override Dictionary<string, object?> Decode() => new();

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(20108, fields);
    }
}

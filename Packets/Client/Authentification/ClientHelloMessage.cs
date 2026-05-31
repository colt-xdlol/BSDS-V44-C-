namespace BSDS.Packets.Client.Authentification;

public sealed class ClientHelloMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 10100;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?>
        {
            ["Protocol"] = ReadInt(),
            ["KeyVersion"] = ReadInt(),
            ["MajorVersion"] = ReadInt(),
            ["MinorVersion"] = ReadInt(),
            ["Build"] = ReadInt(),
            ["ContentHash"] = ReadString(),
            ["DeviceType"] = ReadInt(),
            ["AppStore"] = ReadInt()
        };
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(20100, fields);
    }
}

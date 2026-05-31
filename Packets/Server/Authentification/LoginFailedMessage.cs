namespace BSDS.Packets.Server.Authentification;

public sealed class LoginFailedMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 20103;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteInt((int)fields["ErrorID"]!);
        WriteString((string?)fields["FingerprintData"]);
        WriteString();
        WriteString((string)fields["ContentURL"]!);
        WriteString();
        WriteString((string?)fields["Message"]);
        WriteInt(0);
        WriteBoolean(false);
        WriteInt(0);
        WriteInt(0);
        WriteInt(0);
        WriteInt(0);
        WriteString();
        WriteInt(0);
        WriteBoolean(true);
        WriteBoolean(true);
        WriteString();
        WriteVInt(0);
        WriteString();
        WriteBoolean(false);
    }

    public override Dictionary<string, object?> Decode() => new();
}

namespace BSDS.Packets.Server.Authentification;

public sealed class OutOfSyncMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 24104;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteVInt((int)fields["ServerChecksum"]!);
        WriteVInt((int)fields["ClientChecksum"]!);
        WriteVInt((int)fields["Tick"]!);
    }

    public override Dictionary<string, object?> Decode() => new();
}

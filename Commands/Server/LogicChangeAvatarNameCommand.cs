namespace BSDS.Commands.Server;

public sealed class LogicChangeAvatarNameCommand(byte[] commandData) : LogicServerCommand(commandData)
{
    public override int GetCommandType() => 201;

    public override byte[] Encode(Dictionary<string, object?> fields)
    {
        WriteString((string)fields["Name"]!);
        WriteVInt(0);
        base.Encode(fields);
        return MessagePayload;
    }

    public override Dictionary<string, object?> Decode(ByteStream callingInstance)
    {
        var fields = new Dictionary<string, object?>
        {
            ["Name"] = callingInstance.ReadString(),
            ["Unk1"] = callingInstance.ReadVInt()
        };
        return LogicServerCommand.DecodeServerHeader(callingInstance, fields);
    }
}

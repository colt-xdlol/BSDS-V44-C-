namespace BSDS.Commands;

public class LogicCommand : ByteStream
{
    public LogicCommand(byte[] commandData) : base(commandData) { }

    public virtual byte[] Encode(Dictionary<string, object?> fields)
    {
        WriteVInt(0);
        WriteVInt(0);
        WriteVLong(0, 0);
        return MessagePayload;
    }

    public static Dictionary<string, object?> DecodeHeader(ByteStream callingInstance, Dictionary<string, object?> fields, bool autoDecode = true)
    {
        fields["TickWhenGiven"] = callingInstance.ReadVInt();
        fields["ExecuteTick"] = callingInstance.ReadVInt();
        fields["ExecutorAccountID"] = callingInstance.ReadVLong();
        if (Configuration.Settings.PrintEnabled && autoDecode)
            Utility.ParseFields(fields);
        return fields;
    }

    public virtual Dictionary<string, object?> Decode(ByteStream callingInstance) =>
        DecodeHeader(callingInstance, new Dictionary<string, object?>());

    public virtual void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields) { }

    public virtual int GetCommandType() => 0;
}

public class LogicServerCommand : LogicCommand
{
    public LogicServerCommand(byte[] commandData) : base(commandData) { }

    public static Dictionary<string, object?> DecodeServerHeader(ByteStream callingInstance, Dictionary<string, object?> fields) =>
        DecodeHeader(callingInstance, fields);
}

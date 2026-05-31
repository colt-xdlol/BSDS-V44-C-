using BSDS.Logic;

namespace BSDS.Packets;

public abstract class PiranhaMessage : ByteStream
{
    public List<byte> MessageBuffer { get; } = [];
    public Dictionary<string, object?> Fields { get; } = [];

    protected PiranhaMessage(byte[] messageData) : base(messageData)
    {
        MessageBuffer.AddRange(messageData);
    }

    public abstract int GetMessageType();
    public virtual int MessageVersion => 0;

    protected void ParseFields(Dictionary<string, object?> fields)
    {
        if (Configuration.Settings.PrintEnabled)
            Utility.ParseFields(fields);
    }

    public bool IsServerToClient()
    {
        var messageType = GetMessageType();
        return (messageType is >= 20000 and < 30000) || messageType == 40000;
    }

    public abstract Dictionary<string, object?> Decode();
    public abstract void Encode(Dictionary<string, object?> fields, Instances.Player? player = null);
    public virtual void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields) { }
}

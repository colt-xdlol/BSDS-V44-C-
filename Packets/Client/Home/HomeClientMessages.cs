namespace BSDS.Packets.Client.Home;

public sealed class GoHomeMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14101;
    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        ReadBoolean();
        return new Dictionary<string, object?>();
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(24101, fields, callingInstance.Player);
    }
}

public sealed class GoHomeFromOfflinePractiseMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14109;
    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        ReadBoolean();
        return new Dictionary<string, object?>();
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(24101, fields, callingInstance.Player);
    }
}

public sealed class AvatarNameCheckRequestMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14600;
    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?> { ["Name"] = ReadString() };
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(20300, fields);
    }
}

public sealed class ChangeAvatarNameMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 10212;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteString((string)fields["Name"]!);
        WriteBoolean((bool)fields["NameSetByUser"]!);
    }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?>
        {
            ["Name"] = ReadString(),
            ["NameSetByUser"] = ReadBoolean()
        };
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        fields["Command"] = new Dictionary<string, object?> { ["ID"] = 201 };
        using var db = new Database.DatabaseHandler();
        var playerData = db.GetPlayer(callingInstance.Player.Id)!;
        playerData.Name = (string)fields["Name"]!;
        playerData.Registered = true;
        db.UpdatePlayerData(playerData, callingInstance);
        Messaging.SendMessage(24111, fields);
    }
}

public sealed class GetPlayerProfileMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14113;
    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?>
        {
            ["PlayerID"] = ReadLong(),
            ["isBattleLog"] = ReadBoolean()
        };
        if ((bool)fields["isBattleLog"]!)
            Wrappers.BattleLogPlayerEntry.Decode(this, fields);
        fields["Unknown"] = ReadVInt();
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(24113, fields);
    }
}

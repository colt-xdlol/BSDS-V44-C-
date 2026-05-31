namespace BSDS.Packets.Server.Home;

public sealed class LobbyInfoMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 23457;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteVInt(ClientsManager.GetCount());
        WriteString($"Project BSDS\nVersion: {player?.ClientVersion ?? "0.0.0"}");
        WriteVInt(0);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class AvatarNameCheckResponseMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 20300;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteBoolean(false);
        WriteInt(0);
        WriteString((string)fields["Name"]!);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class AvailableServerCommandMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 24111;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        var commandDict = (Dictionary<string, object?>)fields["Command"]!;
        var commandId = (int)commandDict["ID"]!;
        WriteVInt(commandId);
        var command = Commands.LogicCommandManager.CreateCommand(commandId, MessagePayload)!;
        MessagePayload = command.Encode(fields);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class PlayerProfileMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 24113;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        using var db = new Database.DatabaseHandler();
        var playerId = (int[])fields["PlayerID"]!;
        var playerData = db.GetPlayer(playerId)!;
        Wrappers.PlayerProfile.Encode(this, fields, playerData);
        WriteBoolean(false);
        WriteDataReference(0);
    }

    public override Dictionary<string, object?> Decode() => new();
}

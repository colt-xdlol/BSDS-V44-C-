using BSDS.Matchmaking;
using BSDS.Wrappers;

namespace BSDS.Packets.Server.Battle;

public sealed class MatchMakingStatusMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 20405;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteInt((int)fields["Seconds"]!);
        WriteInt((int)fields["FoundPlayers"]!);
        WriteInt((int)fields["MaxPlayers"]!);
        WriteInt(0);
        WriteInt(0);
        WriteBoolean((bool)fields["ShowTips"]!);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class MatchMakingCancelledMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 20406;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }
    public override Dictionary<string, object?> Decode() => new();
}

public sealed class MatchmakeFailedMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 24108;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteInt((int)fields["ErrorCode"]!);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class StartLoadingMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 20559;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        var self = (BattlePlayerState)fields["LogicPlayer"]!;
        var allPlayers = (List<BattlePlayerState>)fields["AllPlayers"]!;
        var location = (int)fields["Location"]!;
        var gameMode = (int)fields["GameModeVariation"]!;

        WriteInt(allPlayers.Count);
        WriteInt(self.PlayerIndex);
        WriteInt(self.TeamIndex);
        WriteInt(allPlayers.Count);

        foreach (var battlePlayer in allPlayers)
            LogicBattlePlayer.Encode(this, battlePlayer, battlePlayer.Connection.Player);

        WriteInt(0);
        WriteInt(0);
        WriteInt(0);

        WriteVInt(gameMode);
        WriteVInt(1);
        WriteVInt(1);
        WriteBoolean(true);
        WriteVInt(0);
        WriteVInt(0);
        WriteDataReference(15, location);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class UdpConnectionInfoMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 24112;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteVInt((int)fields["ServerPort"]!);
        WriteString((string)fields["ServerDomain"]!);
        WriteInt(10);
        var sessionId = Convert.ToInt64(fields["SessionId"]);
        WriteLongLong(sessionId);
        WriteShort(0);
        WriteInt(0);
    }

    public override Dictionary<string, object?> Decode() => new();
}

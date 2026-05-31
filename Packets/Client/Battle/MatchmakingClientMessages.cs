using BSDS.Wrappers;

namespace BSDS.Packets.Client.Battle;

public sealed class MatchmakeRequestMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14103;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var brawlerRef = ReadDataReference();
        ReadVInt();
        ReadVInt();
        var eventSlot = ReadVInt();
        ReadVInt();

        return new Dictionary<string, object?>
        {
            ["BrawlerId"] = brawlerRef?[1] ?? 0,
            ["EventSlot"] = eventSlot
        };
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        var brawlerId = (int)fields["BrawlerId"]!;
        var eventSlot = (int)fields["EventSlot"]!;
        if (eventSlot <= 0) eventSlot = 1;

        if (!Matchmaking.OwnMatchmakingManager.TryJoinQueue(callingInstance, eventSlot, brawlerId, 0))
        {
            Messaging.SendMessage(24108, new Dictionary<string, object?>
            {
                ["Socket"] = callingInstance.Stream,
                ["ErrorCode"] = 19
            });
        }
    }
}

public sealed class CancelMatchmakingMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14106;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }
    public override Dictionary<string, object?> Decode() => new();

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        Matchmaking.OwnMatchmakingManager.LeaveQueue(callingInstance);
    }
}

public sealed class ClientInfoMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 10177;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        return new Dictionary<string, object?> { ["InterfaceType"] = ReadString() };
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        if (!callingInstance.InBattle || callingInstance.BattleSessionId == 0) return;

        var iface = fields["InterfaceType"]?.ToString() ?? string.Empty;
        if (iface is not ("wlan0" or "tun0" or "Wi-Fi" or "Ethernet")) return;

        Messaging.SendMessage(24112, new Dictionary<string, object?>
        {
            ["Socket"] = callingInstance.Stream,
            ["ServerPort"] = callingInstance.BattleUdpPort,
            ["ServerDomain"] = Configuration.Settings.BattleHost,
            ["SessionId"] = callingInstance.BattleSessionId
        });
    }
}

public sealed class SinglePlayerMatchRequestMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14118;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }
    public override Dictionary<string, object?> Decode() => new();

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        // Training mode — still solo, not online matchmaking.
        fields["Socket"] = callingInstance.Stream;
        fields["Rank"] = 1;
        fields["HeroesCount"] = 1;
        fields["Heroes"] = new List<Dictionary<string, object?>>
        {
            new()
            {
                ["IsPlayer"] = true,
                ["Team"] = 0,
                ["PlayerName"] = callingInstance.Player.Name,
                ["Brawler"] = new Dictionary<string, object?>
                {
                    ["ID"] = new[] { 16, callingInstance.Player.SelectedBrawlers.FirstOrDefault() },
                    ["SkinID"] = new[] { 0, -1 }
                }
            }
        };
        Messaging.SendMessage(23456, fields, callingInstance.Player);
    }
}

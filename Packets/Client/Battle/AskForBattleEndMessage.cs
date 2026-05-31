namespace BSDS.Packets.Client.Battle;

public sealed class AskForBattleEndMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14110;
    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?>
        {
            ["Unk1"] = ReadVInt(),
            ["Result"] = ReadVInt(),
            ["Rank"] = ReadVInt(),
            ["MapID"] = ReadDataReference(),
            ["HeroesCount"] = ReadVInt()
        };
        var heroes = new List<Dictionary<string, object?>>();
        for (var i = 0; i < (int)fields["HeroesCount"]!; i++)
        {
            heroes.Add(new Dictionary<string, object?>
            {
                ["Brawler"] = new Dictionary<string, object?>
                {
                    ["ID"] = ReadDataReference(),
                    ["SkinID"] = ReadDataReference()
                },
                ["Team"] = ReadVInt(),
                ["IsPlayer"] = ReadBoolean(),
                ["PlayerName"] = ReadString()
            });
        }
        fields["Heroes"] = heroes;
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(23456, fields, callingInstance.Player);
        if (callingInstance.BattleSessionId != 0)
            Matchmaking.BattleSessionRegistry.RemovePlayer(callingInstance.BattleSessionId, callingInstance);
        callingInstance.InBattle = false;
        callingInstance.BattleSessionId = 0;
    }
}

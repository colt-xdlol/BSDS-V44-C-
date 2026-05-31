using BSDS.Logic;

namespace BSDS.Wrappers;

public static class PlayerDisplayData
{
    public static void Encode(ByteStream callingInstance, Instances.PlayerData playerData)
    {
        callingInstance.WriteString(playerData.Name);
        callingInstance.WriteVInt(100);
        callingInstance.WriteVInt(28000000 + playerData.Thumbnail);
        callingInstance.WriteVInt(43000000 + playerData.Namecolor);
        callingInstance.WriteVInt(0);
    }

    public static void Decode(ByteStream callingInstance, Dictionary<string, object?> fields)
    {
        fields["PlayerDisplayData"] = new Dictionary<string, object?>
        {
            ["Name"] = callingInstance.ReadString(),
            ["Unknown"] = callingInstance.ReadVInt(),
            ["Thumbnail"] = callingInstance.ReadVInt(),
            ["Namecolor"] = callingInstance.ReadVInt(),
            ["Unknown2"] = callingInstance.ReadVInt()
        };
    }
}

public static class BattleLogPlayerEntry
{
    public static void Decode(ByteStream callingInstance, Dictionary<string, object?> fields)
    {
        var entry = new Dictionary<string, object?>
        {
            ["Unkown1"] = callingInstance.ReadVInt(),
            ["Unkown2"] = callingInstance.ReadLong(),
            ["Unkown3"] = callingInstance.ReadVInt(),
            ["Unkown4"] = callingInstance.ReadBoolean()
        };
        var countVal = callingInstance.ReadVInt();
        entry["Unkown5"] = countVal;
        var entries = new Dictionary<string, Dictionary<string, object?>>();
        for (var i = 0; i < countVal; i++)
        {
            entries[i.ToString()] = new Dictionary<string, object?>
            {
                ["Unknown1"] = callingInstance.ReadDataReference(),
                ["Unknown2"] = callingInstance.ReadVInt(),
                ["Unknown3"] = callingInstance.ReadVInt(),
                ["Unknown4"] = callingInstance.ReadVInt()
            };
        }
        entry["Entries"] = entries;
        entry["Unkown6"] = callingInstance.ReadVInt();
        fields["BattleLogEntry"] = entry;
        PlayerDisplayData.Decode(callingInstance, fields);
    }
}

public static class PlayerProfile
{
    public static void Encode(ByteStream callingInstance, Dictionary<string, object?> fields, Instances.PlayerData playerData)
    {
        var playerId = (int[])fields["PlayerID"]!;
        callingInstance.EncodeLogicLong(new LogicLong(playerId[0], playerId[1]));
        callingInstance.WriteDataReference(0);

        var sortedBrawlers = playerData.OwnedBrawlers
            .OrderByDescending(kv => kv.Value.Trophies)
            .Select(kv => kv.Key)
            .ToList();

        callingInstance.WriteVInt(sortedBrawlers.Count);
        foreach (var brawlerId in sortedBrawlers)
        {
            var brawlerData = playerData.OwnedBrawlers[brawlerId];
            callingInstance.WriteDataReference(16, int.Parse(brawlerId));
            if (brawlerData.Skins.Count > 0)
                callingInstance.WriteDataReference(29, brawlerData.Skins[0]);
            else
                callingInstance.WriteDataReference(0);
            callingInstance.WriteVInt(brawlerData.Trophies);
            callingInstance.WriteVInt(brawlerData.HighestTrophies);
            callingInstance.WriteVInt(brawlerData.PowerLevel);
        }

        callingInstance.WriteVInt(16);
        WriteStat(callingInstance, 1, 9999);
        WriteStat(callingInstance, 2, playerData.Experience);
        WriteStat(callingInstance, 3, playerData.Trophies);
        WriteStat(callingInstance, 4, playerData.HighestTrophies);
        WriteStat(callingInstance, 5, sortedBrawlers.Count);
        WriteStat(callingInstance, 8, 9999);
        WriteStat(callingInstance, 11, 9999);
        WriteStat(callingInstance, 9, 0);
        WriteStat(callingInstance, 12, 0);
        WriteStat(callingInstance, 13, 100);
        WriteStat(callingInstance, 14, 0);
        WriteStat(callingInstance, 15, 9999);
        WriteStat(callingInstance, 16, 0);
        WriteStat(callingInstance, 18, 0);
        WriteStat(callingInstance, 17, 0);
        WriteStat(callingInstance, 19, 0);

        PlayerDisplayData.Encode(callingInstance, playerData);
    }

    private static void WriteStat(ByteStream stream, int id, int value)
    {
        stream.WriteVInt(id);
        stream.WriteVInt(value);
    }
}

using System.Text.Json;
using BSDS.Database;

using BSDS.Instances;

namespace BSDS.Commands.Client;

public sealed class LogicSetPlayerThumbnailCommand(byte[] commandData) : LogicCommand(commandData)
{
    public override int GetCommandType() => 505;

    public override Dictionary<string, object?> Decode(ByteStream callingInstance)
    {
        var fields = new Dictionary<string, object?>();
        DecodeHeader(callingInstance, fields, false);
        fields["ThumbnailID"] = callingInstance.ReadDataReference();
        Utility.ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        using var db = new DatabaseHandler();
        var entry = db.GetPlayerEntry(callingInstance.Player.Id)!;
        var playerData = JsonSerializer.Deserialize<Instances.PlayerData>(entry.Value.Data)!;
        var thumbnailId = (int[]?)fields["ThumbnailID"];
        if (thumbnailId is not null)
            playerData.Thumbnail = thumbnailId[1];
        db.UpdatePlayerData(playerData, callingInstance);
    }
}

public sealed class LogicSetPlayerNameColorCommand(byte[] commandData) : LogicCommand(commandData)
{
    public override int GetCommandType() => 527;

    public override Dictionary<string, object?> Decode(ByteStream callingInstance)
    {
        var fields = new Dictionary<string, object?>();
        DecodeHeader(callingInstance, fields, false);
        fields["ColorID"] = callingInstance.ReadDataReference();
        Utility.ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        using var db = new DatabaseHandler();
        var entry = db.GetPlayerEntry(callingInstance.Player.Id)!;
        var playerData = JsonSerializer.Deserialize<Instances.PlayerData>(entry.Value.Data)!;
        var colorId = (int[]?)fields["ColorID"];
        if (colorId is not null)
            playerData.Namecolor = colorId[1];
        db.UpdatePlayerData(playerData, callingInstance);
    }
}

public sealed class LogicPurchaseOfferCommand(byte[] commandData) : LogicCommand(commandData)
{
    public override int GetCommandType() => 519;

    public override Dictionary<string, object?> Decode(ByteStream callingInstance)
    {
        var fields = new Dictionary<string, object?>();
        DecodeHeader(callingInstance, fields, false);
        fields["Unk1"] = callingInstance.ReadVInt();
        fields["Unk2"] = callingInstance.ReadDataReference();
        Utility.ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        if (fields["Unk1"] is not int unk1 || unk1 != 0) return;
        using var db = new DatabaseHandler();
        var entry = db.GetPlayerEntry(callingInstance.Player.Id)!;
        var playerData = JsonSerializer.Deserialize<Instances.PlayerData>(entry.Value.Data)!;
        var latest = PlayerLatestData.Load();
        foreach (var (key, brawler) in playerData.OwnedBrawlers)
        {
            if (latest.OwnedBrawlers.TryGetValue(key, out var latestBrawler))
                brawler.Skins = [.. latestBrawler.Skins];
        }
        playerData.OwnedPins = [.. latest.OwnedPins];
        playerData.OwnedThumbnails = [.. latest.OwnedThumbnails];
        db.UpdatePlayerData(playerData, callingInstance);
        Messaging.SendMessage(24104, new Dictionary<string, object?>
        {
            ["Socket"] = callingInstance.Stream,
            ["ServerChecksum"] = 0,
            ["ClientChecksum"] = 0,
            ["Tick"] = 0
        });
    }
}

internal static class PlayerLatestData
{
    private static PlayerDefaultsSnapshot? _snapshot;

    public static PlayerDefaultsSnapshot Load()
    {
        if (_snapshot is not null) return _snapshot;
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "PlayerDefaults.json"));
        var defaults = JsonSerializer.Deserialize<PlayerDefaultsSnapshot>(json)!;
        _snapshot = defaults;
        return defaults;
    }
}

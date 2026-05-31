using System.Text.Json;
using BSDS.Database;
using BSDS.Instances;
using BSDS.Wrappers;

namespace BSDS.Packets.Server.Alliance;

public sealed class AllianceResponseMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 24333;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null)
    {
        WriteVInt((int)fields["ResponseID"]!);
        WriteVInt(0);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class MyAllianceMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 24399;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null)
    {
        if (player is null) return;
        if (fields.TryGetValue("HasClub", out var hasClub) && hasClub is true)
        {
            using var clubDb = new ClubDatabaseHandler();
            var row = clubDb.GetClubWithLowId(player.AllianceId[1]);
            if (row is null)
            {
                WriteVInt(0);
                WriteVInt(0);
                return;
            }

            var clubData = JsonSerializer.Deserialize<ClubData>(row.Value.Data)!;
            var localMember = clubDb.GetMemberWithLowId(clubData, player.Id[1]);
            WriteVInt(1);
            WriteBoolean(true);
            WriteDataReference(25, localMember?.Role ?? 0);
            AllianceHeaderEntry.Encode(this, clubDb, clubData);
            WriteBoolean(false);
        }
        else
        {
            WriteVInt(0);
            WriteVInt(0);
        }
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class AllianceStreamMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 24311;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null)
    {
        if (player is null) return;
        using var clubDb = new ClubDatabaseHandler();
        var row = clubDb.GetClubWithLowId(player.AllianceId[1]);
        if (row is null)
        {
            WriteVInt(0);
            return;
        }

        var clubData = JsonSerializer.Deserialize<ClubData>(row.Value.Data)!;
        WriteVInt(clubData.ChatData.Count);
        foreach (var entry in clubData.ChatData)
            WriteVInt(entry.StreamType);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class AllianceDataMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 24301;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null)
    {
        if (player is null) return;
        var allianceId = (int[])fields["AllianceID"]!;
        using var clubDb = new ClubDatabaseHandler();
        using var db = new DatabaseHandler();
        var row = clubDb.GetClubWithLowId(allianceId[1]);
        if (row is null) return;

        var clubData = JsonSerializer.Deserialize<ClubData>(row.Value.Data)!;
        db.LoadAccount(player, player.Id);

        WriteBoolean(false);
        AllianceHeaderEntry.Encode(this, clubDb, clubData);
        WriteString(clubData.Description);
        WriteVInt(clubData.Members.Count);

        foreach (var (_, memberData) in clubDb.GetMembersSorted(clubData))
        {
            var playerEntry = db.GetPlayerEntry([memberData.HighID, memberData.LowID]);
            if (playerEntry is null) continue;
            var playerData = JsonSerializer.Deserialize<PlayerData>(playerEntry.Value.Data)!;
            WriteLong(memberData.HighID, memberData.LowID);
            WriteVInt(memberData.Role);
            WriteVInt(playerData.Trophies);
            WriteVInt(0);
            WriteVInt(0);
            WriteVInt(0);
            WriteBoolean(false);
            WriteString(playerData.Name);
            WriteVInt(100);
            WriteVInt(28000000 + playerData.Thumbnail);
            WriteVInt(43000000 + playerData.Namecolor);
            WriteVInt(46000000);
            WriteVInt(-1);
            WriteBoolean(false);
            WriteVInt(0);
        }
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class JoinableAllianceListMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 24304;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null)
    {
        if (player is null) return;
        using var clubDb = new ClubDatabaseHandler();
        var allClubs = clubDb.GetAllClubByRegion(player.Region);

        var maxClub = allClubs.Count switch
        {
            0 => -1,
            >= 50 => 50,
            _ => allClubs.Count
        };

        WriteVInt(maxClub <= 0 ? 0 : maxClub);

        if (maxClub <= 0) return;

        var list = maxClub >= 50 ? allClubs.Take(50) : allClubs;
        foreach (var clubData in list)
            AllianceHeaderEntry.Encode(this, clubDb, clubData);
    }

    public override Dictionary<string, object?> Decode() => new();
}

public sealed class ChangeAllianceSettingsOkMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 24313;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null)
    {
        if (player is null) return;
        using var clubDb = new ClubDatabaseHandler();
        using var db = new DatabaseHandler();
        var row = clubDb.GetClubWithLowId(player.AllianceId[1]);
        if (row is null) return;

        var clubData = JsonSerializer.Deserialize<ClubData>(row.Value.Data)!;
        db.LoadAccount(player, player.Id);

        AllianceHeaderEntry.Encode(this, clubDb, clubData);
        WriteString(clubData.Description);
        WriteVInt(clubData.Members.Count);

        foreach (var (_, memberData) in clubDb.GetMembersSorted(clubData))
        {
            var playerEntry = db.GetPlayerEntry([memberData.HighID, memberData.LowID]);
            if (playerEntry is null) continue;
            var playerData = JsonSerializer.Deserialize<PlayerData>(playerEntry.Value.Data)!;
            WriteLong(memberData.HighID, memberData.LowID);
            WriteVInt(memberData.Role);
            WriteVInt(playerData.Trophies);
            WriteVInt(0);
            WriteVInt(0);
            WriteVInt(0);
            WriteBoolean(false);
            WriteString(playerData.Name);
            WriteVInt(100);
            WriteVInt(28000000 + playerData.Thumbnail);
            WriteVInt(43000000 + playerData.Namecolor);
            WriteVInt(46000000);
            WriteVInt(-1);
            WriteBoolean(false);
            WriteVInt(0);
        }
    }

    public override Dictionary<string, object?> Decode() => new();
}

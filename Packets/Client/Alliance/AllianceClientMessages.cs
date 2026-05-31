using System.Text.Json;
using BSDS.Database;
using BSDS.Instances;

namespace BSDS.Packets.Client.Alliance;

public sealed class CreateAllianceMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 14301;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?>
        {
            ["Name"] = ReadString(),
            ["Description"] = ReadString(),
            ["Badge"] = ReadDataReference(),
            ["Region"] = ReadDataReference(),
            ["Type"] = ReadVInt(),
            ["RequiredTrophies"] = ReadVInt(),
            ["FamilyFriendly"] = ReadBoolean()
        };
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        using var db = new DatabaseHandler();
        using var clubDb = new ClubDatabaseHandler();
        fields["Socket"] = callingInstance.Stream;

        db.LoadAccount(callingInstance.Player, callingInstance.Player.Id);

        fields["ClubID"] = Utility.GetRandomId();
        var clubInfo = Instances.Alliance.CreateClubData(callingInstance, fields);
        fields["ClubInfo"] = clubInfo;
        clubDb.CreateClub(((int[])fields["ClubID"]!)[1], clubInfo);

        callingInstance.Player.AllianceId = (int[])fields["ClubID"]!;
        db.UpdatePlayerData(callingInstance.Player.ToPlayerData(), callingInstance);

        fields["ResponseID"] = 20;
        Messaging.SendMessage(24333, fields);
        Messaging.SendMessage(24311, fields, callingInstance.Player);
        fields["HasClub"] = true;
        Messaging.SendMessage(24399, fields, callingInstance.Player);
    }
}

public sealed class AskForAllianceDataMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 14302;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?>
        {
            ["AllianceID"] = ReadLong(),
            ["Unk1"] = ReadBoolean()
        };
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(24301, fields, callingInstance.Player);
    }
}

public sealed class AskForJoinableAlliancesListMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 14303;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null) { }

    public override Dictionary<string, object?> Decode() => new();

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        Messaging.SendMessage(24304, fields, callingInstance.Player);
    }
}

public sealed class ChangeAllianceSettingsMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int GetMessageType() => 14316;

    public override void Encode(Dictionary<string, object?> fields, Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?>
        {
            ["Description"] = ReadString(),
            ["Badge"] = ReadDataReference(),
            ["Region"] = ReadDataReference(),
            ["Type"] = ReadVInt(),
            ["RequiredTrophies"] = ReadVInt(),
            ["FamilyFriendly"] = ReadBoolean()
        };
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        using var clubDb = new ClubDatabaseHandler();
        var row = clubDb.GetClubWithLowId(callingInstance.Player.AllianceId[1]);
        if (row is null) return;

        var clubData = JsonSerializer.Deserialize<ClubData>(row.Value.Data)!;
        if (clubData.Members.TryGetValue(callingInstance.Player.Id[1].ToString(), out var member) && member.Role == 2)
        {
            clubData.Description = (string)fields["Description"]!;
            clubData.BadgeID = ((int[])fields["Badge"]!)[1];
            clubData.RegionID = ((int[])fields["Region"]!)[1];
            clubData.Type = (int)fields["Type"]!;
            clubData.TrophiesRequired = (int)fields["RequiredTrophies"]!;
            clubData.FamilyFriendly = (bool)fields["FamilyFriendly"]!;
            clubDb.UpdateClubData(clubData, callingInstance.Player.AllianceId[1]);
            fields["HasClub"] = true;
            Messaging.SendMessage(24399, fields, callingInstance.Player);
            Messaging.SendMessage(24313, fields, callingInstance.Player);
            fields["ResponseID"] = 10;
            Messaging.SendMessage(24333, fields);
        }
        else
        {
            Messaging.SendMessage(24399, fields, callingInstance.Player);
            fields["ResponseID"] = 95;
            Messaging.SendMessage(24333, fields);
        }
    }
}

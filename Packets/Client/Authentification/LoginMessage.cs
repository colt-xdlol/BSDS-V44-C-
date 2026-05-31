using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using BSDS.Database;

namespace BSDS.Packets.Client.Authentification;

public sealed class LoginMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 10101;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        var fields = new Dictionary<string, object?>
        {
            ["AccountID"] = ReadLong(),
            ["PassToken"] = ReadString(),
            ["ClientMajor"] = ReadInt(),
            ["ClientMinor"] = ReadInt(),
            ["ClientBuild"] = ReadInt(),
            ["ResourceSha"] = ReadString(),
            ["Device"] = ReadString(),
            ["PreferredLanguage"] = ReadDataReference(),
            ["PreferredDeviceLanguage"] = ReadString(),
            ["OSVersion"] = ReadString(),
            ["isAndroid"] = ReadBoolean(),
            ["IMEI"] = ReadString(),
            ["AndroidID"] = ReadString(),
            ["isAdvertisingEnabled"] = ReadBoolean(),
            ["AppleIFV"] = ReadString(),
            ["RndKey"] = ReadInt(),
            ["AppStore"] = ReadVInt(),
            ["ClientVersion"] = ReadString(),
            ["TencentOpenId"] = ReadString(),
            ["TencentToken"] = ReadString(),
            ["TencentPlatform"] = ReadVInt(),
            ["DeviceVerifierResponse"] = ReadString(),
            ["AppLicensingSignature"] = ReadString(),
            ["SupercellIdToken"] = ReadCompressedString(),
            ["UpdateMaintenanceMode"] = ReadBoolean(),
            ["YoozooOsdkTicket"] = ReadString(),
            ["YoozooDeviceId"] = ReadString()
        };
        ParseFields(fields);
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        if (fields["ClientMajor"] is not int major || major != 44) return;

        var build = (int)fields["ClientBuild"]!;
        var minor = (int)fields["ClientMinor"]!;
        callingInstance.Player.ClientVersion = $"{major}.{build}.{minor}";
        fields["Socket"] = callingInstance.Stream;

        using var db = new DatabaseHandler();
        var accountId = (int[])fields["AccountID"]!;
        var passToken = (string)fields["PassToken"]!;

        if (db.PlayerExist(passToken, accountId))
        {
            var entry = db.GetPlayerEntry(accountId);
            if (entry is not null)
            {
                var playerData = JsonSerializer.Deserialize<Instances.PlayerData>(entry.Value.Data);
                if (playerData?.AllianceId is null || playerData.AllianceId.Length < 2)
                {
                    playerData!.AllianceId = [0, 0];
                    db.UpdatePlayerData(playerData, callingInstance);
                }
            }
            db.LoadAccount(callingInstance.Player, accountId);
        }
        else
        {
            db.CreateAccount(callingInstance.Player.GetDataTemplate(accountId[0], accountId[1], passToken));
        }

        ClientsManager.AddPlayer(callingInstance.Player.Id, callingInstance);

        var contentUpdateInfo = Utility.GetContentUpdaterInfo();
        if (Configuration.Settings.UseContentUpdater &&
            fields["ResourceSha"]?.ToString() != contentUpdateInfo[1])
        {
            Messaging.SendMessage(20103, new Dictionary<string, object?>
            {
                ["Socket"] = callingInstance.Stream,
                ["ErrorID"] = 7,
                ["Message"] = null,
                ["FingerprintData"] = Utility.GetFingerprintData(contentUpdateInfo[1]),
                ["ContentURL"] = $"http://{GetLocalIp()}:8080"
            });
            return;
        }

        Messaging.SendMessage(20104, fields, callingInstance.Player);
        Messaging.SendMessage(24101, fields, callingInstance.Player);

        var hasClub = false;
        if (callingInstance.Player.AllianceId[1] != 0)
        {
            try
            {
                using var clubDb = new ClubDatabaseHandler();
                var club = clubDb.GetClubWithLowId(callingInstance.Player.AllianceId[1]);
                if (club is not null)
                    JsonSerializer.Deserialize<ClubData>(club.Value.Data);
                hasClub = club is not null;
            }
            catch
            {
                hasClub = false;
            }
        }

        if (!hasClub && callingInstance.Player.AllianceId[1] != 0)
        {
            callingInstance.Player.AllianceId = [0, 0];
            db.UpdatePlayerData(callingInstance.Player.ToPlayerData(), callingInstance);
        }

        fields["HasClub"] = hasClub;
        Messaging.SendMessage(24399, fields, callingInstance.Player);
        if (hasClub)
            Messaging.SendMessage(24311, fields, callingInstance.Player);
    }

    private static string GetLocalIp()
    {
        try
        {
            return Dns.GetHostEntry(Dns.GetHostName())
                .AddressList
                .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)?
                .ToString() ?? "127.0.0.1";
        }
        catch
        {
            return "127.0.0.1";
        }
    }
}

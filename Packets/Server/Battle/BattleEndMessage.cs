namespace BSDS.Packets.Server.Battle;

public sealed class BattleEndMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 23456;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        WriteLong(0, 1);
        WriteLong(0, 1);
        WriteVInt(1);
        WriteVInt((int)fields["Rank"]!);
        WriteVInt(0);
        WriteVInt(1250);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteBoolean(false);
        WriteVInt(0);
        WriteVInt(0);
        WriteBoolean(false);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteBoolean(true);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteVInt(-1);
        WriteBoolean(false);

        var heroes = (List<Dictionary<string, object?>>)fields["Heroes"]!;
        WriteVInt((int)fields["HeroesCount"]!);
        foreach (var heroEntry in heroes)
        {
            WriteBoolean((bool)heroEntry["IsPlayer"]!);
            WriteBoolean((int)heroEntry["Team"]! != 0);
            WriteBoolean((int)heroEntry["Team"]! != 0);
            WriteVInt(1);
            var brawler = (Dictionary<string, object?>)heroEntry["Brawler"]!;
            var brawlerId = (int[]?)brawler["ID"];
            WriteDataReference(brawlerId?[0] ?? 0, brawlerId?[1] ?? -1);
            WriteVInt(1);
            var skinId = (int[]?)brawler["SkinID"];
            WriteDataReference(skinId?[0] ?? 0, skinId?[1] ?? -1);
            WriteVInt(1);
            WriteVInt(1250);
            WriteVInt(1);
            WriteVInt(11);
            WriteVInt(1);
            WriteVInt(0);
            WriteVInt(0);
            WriteVInt(0);
            WriteBoolean((bool)heroEntry["IsPlayer"]!);
            if ((bool)heroEntry["IsPlayer"]! && player is not null)
                WriteLong(player.Id[0], player.Id[1]);
            WriteString((string)heroEntry["PlayerName"]!);
            WriteVInt(100);
            WriteVInt(28000000);
            WriteVInt(43000000);
            WriteVInt(46000000);
            if ((bool)heroEntry["IsPlayer"]!)
            {
                WriteBoolean(true);
                WriteVLong(5, 4181497);
                WriteString("Orange eSPORT");
                WriteDataReference(8, 16);
            }
        }

        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(2);
        WriteVInt(1);
        WriteVInt(1250);
        WriteVInt(1250);
        WriteVInt(5);
        WriteVInt(999999);
        WriteVInt(999999);
        WriteDataReference(28, 0);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteVInt(0);
        WriteVInt(0);
        WriteBoolean(false);
        WriteVInt(-1);
        WriteBoolean(false);
    }

    public override Dictionary<string, object?> Decode() => new();
}

using BSDS.Static;

namespace BSDS.Packets.Server.Home;

public sealed class OwnHomeDataMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 24101;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        if (player is null) return;

        var ownedBrawlersCount = player.OwnedBrawlers.Count;
        var ownedPinsCount = player.OwnedPins.Count;
        var ownedThumbnailCount = player.OwnedThumbnails.Count;
        var ownedSkins = new List<int>();
        foreach (var brawlerInfo in player.OwnedBrawlers.Values)
        {
            if (brawlerInfo.Skins.Count > 0)
                ownedSkins.AddRange(brawlerInfo.Skins);
        }

        WriteVInt((int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(player.Trophies);
        WriteVInt(player.HighestTrophies);
        WriteVInt(player.HighestTrophies);
        WriteVInt(player.TrophyRoadTier);
        WriteVInt(player.Experience);
        WriteDataReference(28, player.Thumbnail);
        WriteDataReference(43, player.Namecolor);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(ownedSkins.Count);
        foreach (var skinId in ownedSkins)
            WriteDataReference(29, skinId);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(player.HighestTrophies);
        WriteVInt(0);
        WriteVInt(1);
        WriteBoolean(true);
        WriteVInt(player.TokensDoubler);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(141);
        WriteVInt(135);
        WriteVInt(5);
        WriteVInt(93);
        WriteVInt(206);
        WriteVInt(456);
        WriteVInt(792);
        WriteVInt(729);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteBoolean(true);
        WriteVInt(2);
        WriteVInt(2);
        WriteVInt(2);
        WriteVInt(0);
        WriteVInt(0);

        var shopData = StaticData.ShopData!;
        WriteVInt(1 + shopData.Offers.Count);
        WriteVInt(1);
        for (var _ = 0; _ < 1; _++)
        {
            WriteVInt(6);
            WriteVInt(0);
            WriteDataReference(0);
            WriteVInt(0);
        }
        WriteVInt(0);
        WriteVInt(666);
        WriteVInt(950400);
        WriteVInt(2);
        WriteVInt(0);
        WriteBoolean(false);
        WriteVInt(3917);
        WriteVInt(0);
        WriteBoolean(false);
        WriteVInt(49);
        WriteInt(0);
        WriteString("Update Database");
        WriteBoolean(false);
        WriteString();
        WriteVInt(-1);
        WriteBoolean(false);
        WriteVInt(0);
        WriteVInt(0);
        WriteString();
        WriteBoolean(false);
        WriteBoolean(false);

        foreach (var offer in shopData.Offers)
        {
            WriteVInt(offer.RewardsCount);
            foreach (var reward in offer.Rewards)
            {
                WriteVInt(reward.ItemType);
                WriteVInt(reward.Amount);
                if (reward.CsvID1 != 0)
                    WriteDataReference(reward.CsvID1, reward.CsvID2);
                else
                    WriteDataReference(0);
                WriteVInt(reward.SkinID);
            }
            WriteVInt(offer.Currency);
            WriteVInt(offer.Cost);
            WriteVInt(offer.Time);
            WriteVInt(0);
            WriteVInt(0);
            WriteBoolean(offer.Claim);
            WriteVInt(0);
            WriteVInt(0);
            WriteBoolean(offer.DailyOffer);
            WriteVInt(offer.OldPrice);
            WriteInt(0);
            WriteString(offer.Text == "None" ? null : offer.Text);
            WriteBoolean(false);
            WriteString(offer.Background == "None" ? null : offer.Background);
            WriteVInt(-1);
            WriteBoolean(offer.Processed);
            WriteVInt(offer.TypeBenefit);
            WriteVInt(offer.Benefit);
            WriteString();
            WriteBoolean(offer.OneTimeOffer);
            WriteBoolean(offer.Claimed);
        }

        WriteVInt(player.Tokens);
        WriteVInt(-1);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(player.SelectedBrawlers.Count);
        foreach (var brawler in player.SelectedBrawlers)
            WriteDataReference(16, brawler);
        WriteString(player.Region);
        WriteString(player.ContentCreator);
        WriteVInt(20);
        WriteLong(2, 1);
        WriteLong(3, 0);
        WriteLong(4, 0);
        WriteLong(6, 0);
        WriteLong(7, 0);
        WriteLong(8, 0);
        WriteLong(9, 1);
        WriteLong(10, 0);
        WriteLong(12, 1);
        WriteLong(14, 0);
        WriteLong(15, 0);
        WriteLong(16, 1);
        WriteLong(17, 0);
        WriteLong(18, 1);
        WriteLong(19, 0);
        WriteLong(20, 0);
        WriteLong(21, 0);
        WriteLong(22, 1);
        WriteLong(23, 0);
        WriteLong(24, 1);
        WriteVInt(0);
        WriteVInt(2);
        for (var i = 9; i < 11; i++)
        {
            WriteVInt(i);
            WriteVInt(34500);
            WriteBoolean(true);
            WriteVInt(0);
            WriteByte(2);
            WriteInt(unchecked((int)4294967292L));
            WriteInt(unchecked((int)4294967295L));
            WriteInt(511);
            WriteInt(0);
            WriteByte(1);
            WriteInt(unchecked((int)4294967292L));
            WriteInt(unchecked((int)4294967295L));
            WriteInt(511);
            WriteInt(0);
        }
        WriteVInt(0);
        WriteBoolean(true);
        WriteVInt(0);
        WriteBoolean(true);
        WriteVInt(ownedPinsCount + ownedThumbnailCount);
        foreach (var pin in player.OwnedPins)
        {
            WriteDataReference(52, pin);
            WriteVInt(1);
            WriteVInt(1);
            WriteVInt(1);
        }
        foreach (var thumb in player.OwnedThumbnails)
        {
            WriteDataReference(28, thumb);
            WriteVInt(1);
            WriteVInt(1);
            WriteVInt(1);
        }
        WriteBoolean(false);
        WriteInt(0);
        WriteVInt(0);
        WriteVInt(25);
        foreach (var v in new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 20, 21, 22, 23, 24, 30, 31, 32 })
            WriteVInt(v);
        WriteVInt(3);
        var eventIndex = 1;
        foreach (var mapId in new[] { 5, 7, 24 })
        {
            WriteVInt(-1);
            WriteVInt(eventIndex);
            WriteVInt(0);
            WriteVInt(51208);
            WriteVInt(0);
            WriteDataReference(15, mapId);
            WriteVInt(-1);
            WriteVInt(2);
            WriteString();
            WriteVInt(0);
            WriteVInt(0);
            WriteVInt(0);
            WriteVInt(0);
            WriteVInt(0);
            WriteVInt(0);
            WriteBoolean(false);
            WriteVInt(0);
            WriteBoolean(false);
            WriteVInt(0);
            WriteVInt(0);
            WriteBoolean(false);
            WriteBoolean(false);
            WriteBoolean(false);
            WriteVInt(-1);
            WriteBoolean(false);
            WriteBoolean(false);
            eventIndex++;
        }
        WriteVInt(0);
        ByteStreamHelper.EncodeIntList(this, [20, 35, 75, 140, 290, 480, 800, 1250, 1875, 2800]);
        ByteStreamHelper.EncodeIntList(this, [20, 50, 140, 280]);
        ByteStreamHelper.EncodeIntList(this, [150, 400, 1200, 2600]);
        WriteBoolean(true);
        WriteVInt(0);
        WriteVInt(22);
        WriteLong(10008, 501);
        WriteLong(65, 2);
        WriteLong(1, 41000039);
        WriteLong(60, 36270);
        WriteLong(66, 1);
        WriteLong(61, 36270);
        WriteLong(47, 41381);
        WriteLong(48, 41381);
        WriteLong(50, 0);
        WriteLong(1100, 500);
        WriteLong(1101, 500);
        WriteLong(1003, 1);
        WriteLong(36, 0);
        WriteLong(14, 0);
        WriteLong(31, 0);
        WriteLong(79, 149999);
        WriteLong(80, 160000);
        WriteLong(28, 4);
        WriteLong(74, 1);
        WriteLong(78, 1);
        WriteLong(17, 4);
        WriteLong(10046, 1);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteLong(player.Id[0], player.Id[1]);
        WriteVInt(0);
        WriteVInt(-1);
        WriteBoolean(false);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteBoolean(false);
        WriteVLong(player.Id[0], player.Id[1]);
        WriteVLong(0, 0);
        WriteVLong(0, 0);
        WriteString(player.Name);
        WriteBoolean(player.Registered);
        WriteInt(0);
        WriteVInt(16);
        WriteVInt(3 + ownedBrawlersCount);
        foreach (var brawlerInfo in player.OwnedBrawlers.Values)
        {
            WriteDataReference(23, brawlerInfo.CardId);
            WriteVInt(-1);
            WriteVInt(1);
        }
        WriteDataReference(5, 8);
        WriteVInt(-1);
        WriteVInt(player.Coins);
        WriteDataReference(5, 10);
        WriteVInt(-1);
        WriteVInt(player.StarPoints);
        WriteDataReference(5, 13);
        WriteVInt(-1);
        WriteVInt(99999);
        WriteVInt(ownedBrawlersCount);
        foreach (var (brawlerIdStr, brawlerInfo) in player.OwnedBrawlers)
        {
            WriteDataReference(16, int.Parse(brawlerIdStr));
            WriteVInt(-1);
            WriteVInt(brawlerInfo.Trophies);
        }
        WriteVInt(ownedBrawlersCount);
        foreach (var (brawlerIdStr, brawlerInfo) in player.OwnedBrawlers)
        {
            WriteDataReference(16, int.Parse(brawlerIdStr));
            WriteVInt(-1);
            WriteVInt(brawlerInfo.HighestTrophies);
        }
        WriteVInt(0);
        WriteVInt(ownedBrawlersCount);
        foreach (var (brawlerIdStr, brawlerInfo) in player.OwnedBrawlers)
        {
            WriteDataReference(16, int.Parse(brawlerIdStr));
            WriteVInt(-1);
            WriteVInt(brawlerInfo.PowerPoints);
        }
        WriteVInt(ownedBrawlersCount);
        foreach (var (brawlerIdStr, brawlerInfo) in player.OwnedBrawlers)
        {
            WriteDataReference(16, int.Parse(brawlerIdStr));
            WriteVInt(-1);
            WriteVInt(brawlerInfo.PowerLevel - 1);
        }
        WriteVInt(0);
        WriteVInt(ownedBrawlersCount);
        foreach (var (brawlerIdStr, brawlerInfo) in player.OwnedBrawlers)
        {
            WriteDataReference(16, int.Parse(brawlerIdStr));
            WriteVInt(-1);
            WriteVInt(brawlerInfo.State);
        }
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(player.Gems);
        WriteVInt(player.Gems);
        WriteVInt(player.Level);
        WriteVInt(100);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(2);
        WriteVInt(0);
        WriteVInt(0);
        WriteVInt(0);
    }

    public override Dictionary<string, object?> Decode() => new();
}

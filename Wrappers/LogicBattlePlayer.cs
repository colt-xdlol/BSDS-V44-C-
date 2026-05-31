namespace BSDS.Wrappers;

public static class LogicBattlePlayer
{
    public static void Encode(ByteStream stream, Matchmaking.BattlePlayerState state, Instances.Player player)
    {
        stream.WriteLong(0, player.Id[1]);
        stream.WriteVInt(state.PlayerIndex);
        stream.WriteVInt(state.TeamIndex);
        stream.WriteVInt(0);
        stream.WriteInt(0);

        stream.WriteByte(1);
        var brawlerId = state.BrawlerId;
        if (brawlerId <= 0 && player.SelectedBrawlers.Count > 0)
            brawlerId = player.SelectedBrawlers[0];
        stream.WriteDataReference(16, brawlerId);

        stream.WriteBoolean(false);
        EncodeBattleEmotes(stream);
        var skinId = state.SkinId;
        if (skinId <= 0 && player.OwnedBrawlers.TryGetValue(brawlerId.ToString(), out var info) && info.Skins.Count > 0)
            skinId = info.Skins[0];
        stream.WriteDataReference(skinId > 0 ? 29 : 0, skinId > 0 ? skinId : -1);

        stream.WriteString(player.Name);
        stream.WriteVInt(100);
        stream.WriteVInt(28000000 + player.Thumbnail);
        stream.WriteVInt(43000000 + player.Namecolor);
        stream.WriteVInt(0);

        stream.WriteBoolean(false);
        stream.WriteBoolean(false);
        stream.WriteByte(0);
    }

    private static void EncodeBattleEmotes(ByteStream stream)
    {
        stream.WriteVInt(5);
        for (var i = 0; i < 5; i++)
        {
            stream.WriteVInt(0);
            stream.WriteVInt(0);
        }
    }
}

namespace BSDS.Packets.Server.Authentification;

public sealed class LoginOkMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 1;
    public override int GetMessageType() => 20104;

    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null)
    {
        if (player is null) return;
        WriteLong(player.Id[0], player.Id[1]);
        WriteLong(player.Id[0], player.Id[1]);
        WriteString(player.Token);
        WriteString();
        WriteString();
        WriteInt(44);
        WriteInt(226);
        WriteInt(1);
        WriteString("dev");
        WriteInt(0);
        WriteInt(0);
        WriteInt(0);
        WriteString();
        WriteString();
        WriteString();
        WriteInt(0);
        WriteString();
        WriteString("CA");
        WriteString();
        WriteInt(0);
        WriteString();
        WriteInt(2);
        WriteString("https://game-assets.brawlstarsgame.com");
        WriteString("http://a678dbc1c015a893c9fd-4e8cc3b1ad3a3c940c504815caefa967.r87.cf2.rackcdn.com");
        WriteInt(2);
        WriteString("https://event-assets.brawlstars.com");
        WriteString("https://24b999e6da07674e22b0-8209975788a0f2469e68e84405ae4fcf.ssl.cf2.rackcdn.com/event-assets");
        WriteVInt(0);
        WriteCompressedString([]);
        WriteBoolean(true);
        WriteBoolean(false);
        WriteString();
        WriteString();
        WriteString();
        WriteString("https://play.google.com/store/apps/details?id=com.supercell.brawlstars");
        WriteString();
        WriteBoolean(false);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteBoolean(false);
        WriteBoolean(false);
    }

    public override Dictionary<string, object?> Decode() => new();
}

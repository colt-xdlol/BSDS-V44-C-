namespace BSDS;

public static class Configuration
{
    public static readonly ServerSettings Settings = new()
    {
        DisableNagle = true,
        PrintEnabled = true,
        UseContentUpdater = false,
        Proxy = false,
        DumpPacket = false,
        Blacklist = [24109],
        DumpMajor = 44,
        BattleHost = "127.0.0.1",
        TcpPort = 9339,
        UdpPort = 9338,
        MinPlayersToStart = 2,
        MaxPlayersPerMatch = 6,
        MatchmakingSearchSeconds = 10
    };
}

public sealed class ServerSettings
{
    public bool DisableNagle { get; init; }
    public bool PrintEnabled { get; init; }
    public bool UseContentUpdater { get; init; }
    public bool Proxy { get; init; }
    public bool DumpPacket { get; init; }
    public int[] Blacklist { get; init; } = [];
    public int DumpMajor { get; init; }

    /// <summary>Public IP/hostname clients use for UDP battles (set your LAN/WAN IP).</summary>
    public string BattleHost { get; init; } = "127.0.0.1";
    public int TcpPort { get; init; } = 9339;
    public int UdpPort { get; init; } = 9338;
    public int MinPlayersToStart { get; init; } = 2;
    public int MaxPlayersPerMatch { get; init; } = 6;
    public int MatchmakingSearchSeconds { get; init; } = 10;
}

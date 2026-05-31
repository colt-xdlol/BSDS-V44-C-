using System.Net;
using BSDS.Matchmaking;
using BSDS.Static;
using BSDS.Udp;

namespace BSDS;

internal static class Program
{
    private static void Main()
    {
        var dumpDir = $"HexDumpV{Configuration.Settings.DumpMajor}";
        if (!Directory.Exists(dumpDir))
            Directory.CreateDirectory(dumpDir);

        StaticData.Preload();
        OwnMatchmakingManager.Initialize();
        UdpBattleServer.Start(Configuration.Settings.UdpPort);

        Console.WriteLine($"TCP lobby: 0.0.0.0:{Configuration.Settings.TcpPort}");
        Console.WriteLine($"UDP battles: {Configuration.Settings.BattleHost}:{Configuration.Settings.UdpPort}");
        Console.WriteLine("Set BattleHost in Configuration.cs to your LAN IP for online battles.");

        _ = new ServerConnection(new IPEndPoint(IPAddress.Any, Configuration.Settings.TcpPort));
    }
}

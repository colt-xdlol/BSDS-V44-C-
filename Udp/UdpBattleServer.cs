using System.Net;
using System.Net.Sockets;

namespace BSDS.Udp;

public static class UdpBattleServer
{
    private static UdpClient? _client;
    private static readonly Dictionary<long, Dictionary<IPEndPoint, ClientConnection>> SessionEndpoints = new();
    private static readonly object Lock = new();

    public static void Start(int port)
    {
        _client = new UdpClient(port);
        Console.WriteLine($"UDP battle relay listening on port {port}");
        _ = Task.Run(ReceiveLoopAsync);
    }

    public static void RegisterEndpoint(long sessionId, ClientConnection connection, IPEndPoint endpoint)
    {
        lock (Lock)
        {
            if (!SessionEndpoints.TryGetValue(sessionId, out var map))
            {
                map = new Dictionary<IPEndPoint, ClientConnection>();
                SessionEndpoints[sessionId] = map;
            }
            map[endpoint] = connection;
        }
    }

    private static async Task ReceiveLoopAsync()
    {
        if (_client is null) return;

        while (true)
        {
            try
            {
                var result = await _client.ReceiveAsync();
                var data = result.Buffer;
                if (data.Length < 12) continue;

                var sessionId = ReadSessionId(data);
                var sender = result.RemoteEndPoint;

                RegisterFromPacket(sessionId, sender, data);

                Dictionary<IPEndPoint, ClientConnection>? endpoints;
                lock (Lock)
                {
                    SessionEndpoints.TryGetValue(sessionId, out endpoints);
                }

                if (endpoints is null) continue;

                foreach (var (ep, _) in endpoints)
                {
                    if (ep.Equals(sender)) continue;
                    await _client.SendAsync(data, ep);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UDP relay error: {ex.Message}");
            }
        }
    }

    private static void RegisterFromPacket(long sessionId, IPEndPoint sender, byte[] data)
    {
        var session = Matchmaking.BattleSessionRegistry.Get(sessionId);
        if (session is null) return;

        foreach (var player in session.Players)
        {
            if (player.Connection.InBattle)
                RegisterEndpoint(sessionId, player.Connection, sender);
        }
    }

    private static long ReadSessionId(byte[] data)
    {
        var high = (data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3];
        var low = (data[4] << 24) | (data[5] << 16) | (data[6] << 8) | data[7];
        return Logic.LogicLong.ToLong(high, low);
    }
}

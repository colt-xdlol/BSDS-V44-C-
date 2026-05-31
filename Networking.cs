using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace BSDS;

public sealed class ServerConnection
{
    private readonly TcpListener _listener;

    public ServerConnection(IPEndPoint address)
    {
        _listener = new TcpListener(address);
        _listener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        if (Configuration.Settings.DisableNagle)
            _listener.Server.NoDelay = true;
        SetupConnection();
    }

    private void SetupConnection()
    {
        _listener.Start();
        Console.WriteLine("Listening for new connection...");
        while (true)
        {
            var client = _listener.AcceptTcpClient();
            if (Configuration.Settings.DisableNagle)
                client.NoDelay = true;
            var endpoint = client.Client.RemoteEndPoint as IPEndPoint;
            Console.WriteLine($"New connection with address {endpoint?.Address} on port {endpoint?.Port}");
            _ = Task.Run(() => new ClientConnection(client).RunAsync());
        }
    }
}

public sealed class ClientConnection
{
    private readonly TcpClient _client;
    private DateTime _timeout;

    public NetworkStream Stream => _client.GetStream();
    public Instances.Player Player { get; } = new();
    public IPEndPoint? Address => _client.Client.RemoteEndPoint as IPEndPoint;

    public int EventSlot { get; set; } = 1;
    public int SelectedBrawlerId { get; set; }
    public int SelectedSkinId { get; set; }
    public long BattleSessionId { get; set; }
    public int BattleUdpPort { get; set; }
    public int BattlePlayerIndex { get; set; }
    public bool InMatchmaking { get; set; }
    public bool InBattle { get; set; }

    public ClientConnection(TcpClient client)
    {
        _client = client;
        _timeout = DateTime.UtcNow;
    }

    public async Task RunAsync()
    {
        try
        {
            var buffer = new byte[7];
            while (true)
            {
                await Task.Delay(1);
                var read = await ReadExactAsync(buffer, 7);
                if (read < 7) break;

                var (messageType, payloadLength) = Messaging.ReadHeader(buffer);
                _timeout = DateTime.UtcNow;
                var payload = await ReadExactBytesAsync(payloadLength);

                if (Configuration.Settings.DumpPacket)
                    Utility.DumpPacket(payload, messageType);

                MessageManager.ReceiveMessage(this, messageType, payload);

                if ((DateTime.UtcNow - _timeout).TotalSeconds > 7)
                {
                    Console.WriteLine($"Client with ip: {Address} disconnected!");
                    Disconnect();
                    break;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException)
        {
            Console.WriteLine($"Client with ip: {Address} disconnected!");
            Disconnect();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    private void Disconnect()
    {
        Matchmaking.OwnMatchmakingManager.OnPlayerDisconnected(this);
        var all = ClientsManager.GetAll();
        if (Player.Id[1] != 0 && all.TryGetValue(Player.Id[1], out var entry) && ReferenceEquals(entry.Connection, this))
            ClientsManager.RemovePlayer(Player.Id);
        _client.Close();
    }

    private async Task<int> ReadExactAsync(byte[] buffer, int count)
    {
        var total = 0;
        while (total < count)
        {
            var read = await Stream.ReadAsync(buffer.AsMemory(total, count - total));
            if (read == 0) return total;
            total += read;
        }
        return total;
    }

    private async Task<byte[]> ReadExactBytesAsync(int count)
    {
        var data = new byte[count];
        var total = 0;
        while (total < count)
        {
            var read = await Stream.ReadAsync(data.AsMemory(total, count - total));
            if (read == 0) return [];
            total += read;
        }
        return data;
    }
}

public static class ClientsManager
{
    private static readonly ConcurrentDictionary<int, ClientEntry> PlayersList = new();

    public static void AddPlayer(int[] playerId, ClientConnection connection)
    {
        PlayersList.AddOrUpdate(playerId[1], _ => new ClientEntry { Connection = connection },
            (_, __) => new ClientEntry { Connection = connection });
    }

    public static ClientConnection? GetConnection(int[] playerId) =>
        PlayersList.TryGetValue(playerId[1], out var entry) ? entry.Connection : null;

    public static ClientConnection? GetConnectionByLowId(int lowId) =>
        PlayersList.TryGetValue(lowId, out var entry) ? entry.Connection : null;

    public static void RemovePlayer(int[] playerId)
    {
        if (!PlayersList.TryRemove(playerId[1], out _))
            Console.WriteLine($"Cannot remove socket with id: [{playerId[0]}, {playerId[1]}] Reason: not in the list.");
    }

    public static IReadOnlyDictionary<int, ClientEntry> GetAll() => PlayersList;

    public static int GetCount() => PlayersList.Count;
}

public sealed class ClientEntry
{
    public required ClientConnection Connection { get; init; }
    public NetworkStream Socket => Connection.Stream;
}

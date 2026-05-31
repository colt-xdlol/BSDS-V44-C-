namespace BSDS.Matchmaking;

public sealed class MatchmakingManager
{
    private readonly int _slot;
    private readonly object _lock = new();
    private readonly List<ClientConnection> _players = [];
    private int _secondsRemaining;
    private bool _starting;
    private DateTime _lastSecondTick = DateTime.UtcNow;

    public MatchmakingManager(int slot)
    {
        _slot = slot;
        _secondsRemaining = Configuration.Settings.MatchmakingSearchSeconds;
        _ = Task.Run(UpdateLoopAsync);
    }

    public bool AddPlayer(ClientConnection connection)
    {
        lock (_lock)
        {
            if (_players.Count >= Configuration.Settings.MaxPlayersPerMatch)
                return false;
            if (_players.Any(p => p.Player.Id[1] == connection.Player.Id[1]))
                return false;

            _players.Add(connection);
            connection.InMatchmaking = true;
            _secondsRemaining = Configuration.Settings.MatchmakingSearchSeconds;
            Console.WriteLine($"[Matchmaking slot {_slot}] {connection.Player.Name} joined ({_players.Count} players)");
            return true;
        }
    }

    public void RemovePlayer(ClientConnection connection, bool notify)
    {
        lock (_lock)
        {
            if (!_players.Remove(connection)) return;
            connection.InMatchmaking = false;
            if (notify)
            {
                Messaging.SendMessage(20406, new Dictionary<string, object?> { ["Socket"] = connection.Stream });
            }
        }
    }

    private async Task UpdateLoopAsync()
    {
        while (true)
        {
            await Task.Delay(200);
            List<ClientConnection> snapshot;
            int seconds;
            int found;
            lock (_lock)
            {
                snapshot = [.. _players];
                if (_players.Count == 0)
                {
                    _secondsRemaining = Configuration.Settings.MatchmakingSearchSeconds;
                    _starting = false;
                    continue;
                }

                if (_starting) continue;

                found = _players.Count;
                foreach (var player in snapshot)
                {
                    Messaging.SendMessage(20405, new Dictionary<string, object?>
                    {
                        ["Socket"] = player.Stream,
                        ["Seconds"] = _secondsRemaining,
                        ["FoundPlayers"] = found,
                        ["MaxPlayers"] = Configuration.Settings.MaxPlayersPerMatch,
                        ["ShowTips"] = true
                    });
                }

                if ((DateTime.UtcNow - _lastSecondTick).TotalSeconds >= 1)
                {
                    _lastSecondTick = DateTime.UtcNow;
                    if (_secondsRemaining > 0)
                        _secondsRemaining--;
                }

                var minPlayers = Configuration.Settings.MinPlayersToStart;
                var shouldStart = found >= Configuration.Settings.MaxPlayersPerMatch ||
                                  (found >= minPlayers && _secondsRemaining <= 0);

                if (!shouldStart) continue;

                _starting = true;
                seconds = _secondsRemaining;
            }

            await StartBattleAsync(snapshot);
        }
    }

    private async Task StartBattleAsync(List<ClientConnection> players)
    {
        await Task.Delay(100);
        lock (_lock)
        {
            if (players.Count < Configuration.Settings.MinPlayersToStart)
            {
                _starting = false;
                return;
            }

            var sessionId = OwnMatchmakingManager.NextSessionId();
            var udpPort = Configuration.Settings.UdpPort;
            var mapLocation = 5;

            var battlePlayers = new List<BattlePlayerState>();
            for (var i = 0; i < players.Count; i++)
            {
                var conn = players[i];
                conn.InMatchmaking = false;
                conn.InBattle = true;
                conn.BattleSessionId = sessionId;
                conn.BattleUdpPort = udpPort;
                conn.BattlePlayerIndex = i;
                battlePlayers.Add(new BattlePlayerState(conn, i, i % 2));
            }

            BattleSessionRegistry.Register(sessionId, battlePlayers, udpPort);

            foreach (var state in battlePlayers)
            {
                Messaging.SendMessage(20559, new Dictionary<string, object?>
                {
                    ["Socket"] = state.Connection.Stream,
                    ["LogicPlayer"] = state,
                    ["AllPlayers"] = battlePlayers,
                    ["Location"] = mapLocation,
                    ["GameModeVariation"] = battlePlayers.Count <= 2 ? 6 : 1
                }, state.Connection.Player);
            }

            _players.Clear();
            _secondsRemaining = Configuration.Settings.MatchmakingSearchSeconds;
            _starting = false;
            Console.WriteLine($"[Matchmaking slot {_slot}] Battle started with {battlePlayers.Count} players (session {sessionId})");
        }
    }
}

public sealed class BattlePlayerState
{
    public BattlePlayerState(ClientConnection connection, int playerIndex, int teamIndex)
    {
        Connection = connection;
        PlayerIndex = playerIndex;
        TeamIndex = teamIndex;
        BrawlerId = connection.SelectedBrawlerId > 0 ? connection.SelectedBrawlerId : 0;
        SkinId = connection.SelectedSkinId;
    }

    public ClientConnection Connection { get; }
    public int PlayerIndex { get; }
    public int TeamIndex { get; }
    public int BrawlerId { get; }
    public int SkinId { get; }
}

public static class BattleSessionRegistry
{
    private static readonly Dictionary<long, BattleSession> Sessions = new();
    private static readonly object Lock = new();

    public static void Register(long sessionId, List<BattlePlayerState> players, int udpPort)
    {
        lock (Lock)
        {
            Sessions[sessionId] = new BattleSession(sessionId, players, udpPort);
        }
    }

    public static BattleSession? Get(long sessionId)
    {
        lock (Lock)
        {
            return Sessions.TryGetValue(sessionId, out var session) ? session : null;
        }
    }

    public static void RemovePlayer(long sessionId, ClientConnection connection)
    {
        lock (Lock)
        {
            if (!Sessions.TryGetValue(sessionId, out var session)) return;
            session.Players.RemoveAll(p => p.Connection.Player.Id[1] == connection.Player.Id[1]);
            if (session.Players.Count == 0)
                Sessions.Remove(sessionId);
        }
    }
}

public sealed class BattleSession
{
    public BattleSession(long sessionId, List<BattlePlayerState> players, int udpPort)
    {
        SessionId = sessionId;
        Players = players;
        UdpPort = udpPort;
    }

    public long SessionId { get; }
    public List<BattlePlayerState> Players { get; }
    public int UdpPort { get; }
}

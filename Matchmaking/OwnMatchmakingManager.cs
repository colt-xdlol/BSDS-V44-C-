namespace BSDS.Matchmaking;

public static class OwnMatchmakingManager
{
    private static readonly Dictionary<int, MatchmakingManager> Queues = new();
    private static long _nextSessionId = 1;

    public static void Initialize()
    {
        for (var slot = 1; slot <= 3; slot++)
            Queues[slot] = new MatchmakingManager(slot);
    }

    public static long NextSessionId() => Interlocked.Increment(ref _nextSessionId);

    public static bool TryJoinQueue(ClientConnection connection, int eventSlot, int brawlerId, int skinId)
    {
        if (!Queues.TryGetValue(eventSlot, out var queue))
            eventSlot = 1;

        queue = Queues[eventSlot];
        connection.EventSlot = eventSlot;
        connection.SelectedBrawlerId = brawlerId;
        connection.SelectedSkinId = skinId;
        return queue.AddPlayer(connection);
    }

    public static void LeaveQueue(ClientConnection connection)
    {
        foreach (var queue in Queues.Values)
            queue.RemovePlayer(connection, notify: true);
        connection.InMatchmaking = false;
    }

    public static void OnPlayerDisconnected(ClientConnection connection)
    {
        foreach (var queue in Queues.Values)
            queue.RemovePlayer(connection, notify: false);
        if (connection.BattleSessionId != 0)
            BattleSessionRegistry.RemovePlayer(connection.BattleSessionId, connection);
    }
}

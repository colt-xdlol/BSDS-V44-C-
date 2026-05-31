using System.Text.Json;
using BSDS.Instances;
using Microsoft.Data.Sqlite;

namespace BSDS.Database;

public sealed class DatabaseHandler : IDisposable
{
    private readonly SqliteConnection _conn;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = null };

    public DatabaseHandler()
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "Database", "Files", "player.sqlite");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
        _conn = new SqliteConnection($"Data Source={dbPath}");
        _conn.Open();
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "CREATE TABLE IF NOT EXISTS main (ID INTEGER, Token TEXT, Data JSON)";
        cmd.ExecuteNonQuery();
    }

    public void CreateAccount(PlayerData data)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "INSERT INTO main (ID, Token, Data) VALUES ($id, $token, $data)";
        cmd.Parameters.AddWithValue("$id", data.Id[1]);
        cmd.Parameters.AddWithValue("$token", data.Token);
        cmd.Parameters.AddWithValue("$data", JsonSerializer.Serialize(data, JsonOptions));
        cmd.ExecuteNonQuery();
    }

    public List<int> GetAll()
    {
        var ids = new List<int>();
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "SELECT ID FROM main";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            ids.Add(reader.GetInt32(0));
        return ids;
    }

    public PlayerData? GetPlayer(int[] plrId)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "SELECT Data FROM main WHERE ID = $id";
        cmd.Parameters.AddWithValue("$id", plrId[1]);
        var result = cmd.ExecuteScalar()?.ToString();
        return result is null ? null : JsonSerializer.Deserialize<PlayerData>(result, JsonOptions);
    }

    public (int Id, string Token, string Data)? GetPlayerEntry(int[] plrId)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "SELECT ID, Token, Data FROM main WHERE ID = $id";
        cmd.Parameters.AddWithValue("$id", plrId[1]);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return (reader.GetInt32(0), reader.GetString(1), reader.GetString(2));
    }

    public void LoadAccount(Player player, int[] plrId)
    {
        var data = GetPlayer(plrId);
        if (data is not null)
            player.ApplyFromData(data);
    }

    public void UpdatePlayerData(PlayerData data, ClientConnection connection)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "UPDATE main SET Data = $data WHERE ID = $id";
        cmd.Parameters.AddWithValue("$data", JsonSerializer.Serialize(data, JsonOptions));
        cmd.Parameters.AddWithValue("$id", connection.Player.Id[1]);
        cmd.ExecuteNonQuery();
        LoadAccount(connection.Player, connection.Player.Id);
    }

    public bool PlayerExist(string loginToken, int[] loginId)
    {
        if (!GetAll().Contains(loginId[1])) return false;
        var entry = GetPlayerEntry(loginId);
        return entry is not null && entry.Value.Token == loginToken;
    }

    public void Dispose() => _conn.Dispose();
}

using System.Text.Json;
using System.Text.Json.Serialization;
using BSDS.Files;
using Microsoft.Data.Sqlite;

namespace BSDS.Database;

public sealed class ClubDatabaseHandler : IDisposable
{
    private readonly SqliteConnection _conn;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = null,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public ClubDatabaseHandler()
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "Database", "Files", "club.sqlite");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
        _conn = new SqliteConnection($"Data Source={dbPath}");
        _conn.Open();
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "CREATE TABLE IF NOT EXISTS main (LowID INTEGER, Data JSON)";
        cmd.ExecuteNonQuery();
    }

    public void CreateClub(int lowId, ClubData data)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "INSERT INTO main (LowID, Data) VALUES ($id, $data)";
        cmd.Parameters.AddWithValue("$id", lowId);
        cmd.Parameters.AddWithValue("$data", JsonSerializer.Serialize(data, JsonOptions));
        cmd.ExecuteNonQuery();
    }

    public List<ClubData> GetAllClub()
    {
        var clubs = new List<ClubData>();
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "SELECT Data FROM main";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var club = JsonSerializer.Deserialize<ClubData>(reader.GetString(0)!, JsonOptions);
            if (club is not null) clubs.Add(club);
        }
        return clubs;
    }

    public List<ClubData> GetAllClubByRegion(string regionName)
    {
        var regionId = Regions.GetIdByRegion(regionName);
        return GetAllClub().Where(c => c.RegionID == regionId).ToList();
    }

    public (int LowId, string Data)? GetClubWithLowId(int low)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "SELECT LowID, Data FROM main WHERE LowID = $id";
        cmd.Parameters.AddWithValue("$id", low);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return (reader.GetInt32(0), reader.GetString(1));
    }

    public ClubMember? GetMemberWithLowId(ClubData clubData, int playerLowId) =>
        clubData.Members.TryGetValue(playerLowId.ToString(), out var member) ? member : null;

    public int GetTotalTrophies(ClubData clubData) =>
        clubData.Members.Values.Sum(m => m.Trophies);

    public List<KeyValuePair<string, ClubMember>> GetMembersSorted(ClubData clubData) =>
        clubData.Members.OrderByDescending(kv => kv.Value.Trophies).ToList();

    public void UpdateClubData(ClubData data, int lowId)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "UPDATE main SET Data = $data WHERE LowID = $id";
        cmd.Parameters.AddWithValue("$data", JsonSerializer.Serialize(data, JsonOptions));
        cmd.Parameters.AddWithValue("$id", lowId);
        cmd.ExecuteNonQuery();
    }

    public void Dispose() => _conn.Dispose();
}

public sealed class ClubData
{
    public int HighID { get; set; }
    public int LowID { get; set; }
    public string Name { get; set; } = "Club Name";
    public Dictionary<string, ClubMember> Members { get; set; } = new();
    public string Description { get; set; } = "";
    public int BadgeID { get; set; }
    public int RegionID { get; set; }
    public int Type { get; set; }
    public int TrophiesRequired { get; set; }
    public bool FamilyFriendly { get; set; }
    public List<ClubChatEntry> ChatData { get; set; } = [];
}

public sealed class ClubMember
{
    public int HighID { get; set; }
    public int LowID { get; set; }
    public string Name { get; set; } = "";
    public int Role { get; set; }
    public int Trophies { get; set; }
    [JsonPropertyName("NameColor")] public int NameColor { get; set; }
    public int Thumbnail { get; set; }
}

public sealed class ClubChatEntry
{
    public int StreamType { get; set; }
}

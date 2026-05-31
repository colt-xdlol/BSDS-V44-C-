using System.Text.Json;
using System.Text.Json.Serialization;

namespace BSDS.Instances;

public sealed class Player
{
    public string ClientVersion { get; set; } = "0.0.0";
    public int[] Id { get; set; } = [0, 1];
    public string Token { get; set; } = string.Empty;
    public string Name { get; set; } = "Brawler";
    public int[] AllianceId { get; set; } = [0, 0];
    public bool Registered { get; set; }
    public int Thumbnail { get; set; }
    public int Namecolor { get; set; }
    public string Region { get; set; } = "CA";
    public string ContentCreator { get; set; } = "BSDS";
    public int Coins { get; set; } = 999999;
    public int Gems { get; set; } = 999999;
    public int StarPoints { get; set; } = 999999;
    public int Trophies { get; set; } = 999999;
    public int HighestTrophies { get; set; } = 999999;
    public int TrophyRoadTier { get; set; } = 105;
    public int Experience { get; set; } = 999999;
    public int Level { get; set; } = 500;
    public int Tokens { get; set; } = 200;
    public int TokensDoubler { get; set; } = 1000;
    public List<int> SelectedBrawlers { get; set; } = [56, 54, 48];
    public List<int> OwnedPins { get; set; } = [];
    public List<int> OwnedThumbnails { get; set; } = [];
    public Dictionary<string, BrawlerInfo> OwnedBrawlers { get; set; } = [];

    private static PlayerDefaultsSnapshot? _defaults;

    public Player()
    {
        LoadDefaults();
    }

    private static void LoadDefaults()
    {
        if (_defaults is not null) return;
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "PlayerDefaults.json"));
        _defaults = JsonSerializer.Deserialize<PlayerDefaultsSnapshot>(json, JsonOptions)!;
    }

    public PlayerData GetDataTemplate(int highId, int lowId, string token)
    {
        LoadDefaults();
        if (highId == 0 && lowId == 0)
        {
            Id = [Random.Shared.Next(0, 10), Random.Shared.Next(10000000, 99999999)];
            Token = GenerateToken(40);
        }
        else
        {
            Id = [highId, lowId];
            Token = token;
        }

        ApplyDefaults();

        return ToPlayerData();
    }

    public void ApplyFromData(PlayerData data)
    {
        Id = data.Id;
        Token = data.Token;
        Name = data.Name;
        AllianceId = data.AllianceId.Length >= 2 ? data.AllianceId : [0, 0];
        Registered = data.Registered;
        Thumbnail = data.Thumbnail;
        Namecolor = data.Namecolor;
        Region = data.Region;
        ContentCreator = data.ContentCreator;
        Coins = data.Coins;
        Gems = data.Gems;
        StarPoints = data.StarPoints;
        Trophies = data.Trophies;
        HighestTrophies = data.HighestTrophies;
        TrophyRoadTier = data.TrophyRoadTier;
        Experience = data.Experience;
        Level = data.Level;
        Tokens = data.Tokens;
        TokensDoubler = data.TokensDoubler;
        SelectedBrawlers = data.SelectedBrawlers;
        OwnedPins = data.OwnedPins;
        OwnedThumbnails = data.OwnedThumbnails;
        OwnedBrawlers = data.OwnedBrawlers;
    }

    public PlayerData ToPlayerData() => new()
    {
        Id = Id,
        Token = Token,
        Name = Name,
        AllianceId = AllianceId,
        Registered = Registered,
        Thumbnail = Thumbnail,
        Namecolor = Namecolor,
        Region = Region,
        ContentCreator = ContentCreator,
        Coins = Coins,
        Gems = Gems,
        StarPoints = StarPoints,
        Trophies = Trophies,
        HighestTrophies = HighestTrophies,
        TrophyRoadTier = TrophyRoadTier,
        Experience = Experience,
        Level = Level,
        Tokens = Tokens,
        TokensDoubler = TokensDoubler,
        SelectedBrawlers = SelectedBrawlers,
        OwnedPins = OwnedPins,
        OwnedThumbnails = OwnedThumbnails,
        OwnedBrawlers = OwnedBrawlers
    };

    private void ApplyDefaults()
    {
        Name = _defaults!.Name;
        Registered = _defaults.Registered;
        Thumbnail = _defaults.Thumbnail;
        Namecolor = _defaults.Namecolor;
        Region = _defaults.Region;
        ContentCreator = _defaults.ContentCreator;
        Coins = _defaults.Coins;
        Gems = _defaults.Gems;
        StarPoints = _defaults.StarPoints;
        Trophies = _defaults.Trophies;
        HighestTrophies = _defaults.HighestTrophies;
        TrophyRoadTier = _defaults.TrophyRoadTier;
        Experience = _defaults.Experience;
        Level = _defaults.Level;
        Tokens = _defaults.Tokens;
        TokensDoubler = _defaults.TokensDoubler;
        SelectedBrawlers = [.. _defaults.SelectedBrawlers];
        OwnedPins = [.. _defaults.OwnedPins];
        OwnedThumbnails = [.. _defaults.OwnedThumbnails];
        OwnedBrawlers = _defaults.OwnedBrawlers.ToDictionary(
            kv => kv.Key,
            kv => new BrawlerInfo
            {
                CardId = kv.Value.CardId,
                Skins = [.. kv.Value.Skins],
                Trophies = kv.Value.Trophies,
                HighestTrophies = kv.Value.HighestTrophies,
                PowerLevel = kv.Value.PowerLevel,
                PowerPoints = kv.Value.PowerPoints,
                State = kv.Value.State
            });
    }

    private static string GenerateToken(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return string.Create(length, chars, (span, c) =>
        {
            for (var i = 0; i < span.Length; i++)
                span[i] = c[Random.Shared.Next(c.Length)];
        });
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };
}

public sealed class PlayerData
{
    [JsonPropertyName("ID")] public int[] Id { get; set; } = [0, 1];
    public string Token { get; set; } = string.Empty;
    public string Name { get; set; } = "Brawler";
    [JsonPropertyName("AllianceID")] public int[] AllianceId { get; set; } = [0, 0];
    public bool Registered { get; set; }
    public int Thumbnail { get; set; }
    public int Namecolor { get; set; }
    public string Region { get; set; } = "CA";
    public string ContentCreator { get; set; } = "BSDS";
    public int Coins { get; set; }
    public int Gems { get; set; }
    public int StarPoints { get; set; }
    public int Trophies { get; set; }
    public int HighestTrophies { get; set; }
    public int TrophyRoadTier { get; set; }
    public int Experience { get; set; }
    public int Level { get; set; }
    public int Tokens { get; set; }
    public int TokensDoubler { get; set; }
    public List<int> SelectedBrawlers { get; set; } = [];
    public List<int> OwnedPins { get; set; } = [];
    public List<int> OwnedThumbnails { get; set; } = [];
    public Dictionary<string, BrawlerInfo> OwnedBrawlers { get; set; } = [];
}

public sealed class BrawlerInfo
{
    [JsonPropertyName("CardID")] public int CardId { get; set; }
    public List<int> Skins { get; set; } = [];
    public int Trophies { get; set; }
    public int HighestTrophies { get; set; }
    public int PowerLevel { get; set; }
    public int PowerPoints { get; set; }
    public int State { get; set; }
}

public sealed class PlayerDefaultsSnapshot
{
    public string Name { get; set; } = "Brawler";
    public bool Registered { get; set; }
    public int Thumbnail { get; set; }
    public int Namecolor { get; set; }
    public string Region { get; set; } = "CA";
    public string ContentCreator { get; set; } = "BSDS";
    public int Coins { get; set; }
    public int Gems { get; set; }
    public int StarPoints { get; set; }
    public int Trophies { get; set; }
    public int HighestTrophies { get; set; }
    public int TrophyRoadTier { get; set; }
    public int Experience { get; set; }
    public int Level { get; set; }
    public int Tokens { get; set; }
    public int TokensDoubler { get; set; }
    public List<int> SelectedBrawlers { get; set; } = [];
    public List<int> OwnedPins { get; set; } = [];
    public List<int> OwnedThumbnails { get; set; } = [];
    public Dictionary<string, BrawlerInfo> OwnedBrawlers { get; set; } = [];
}

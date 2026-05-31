using System.Text.Json;

namespace BSDS.Static;

public static class StaticData
{
    public static ShopRoot? ShopData { get; private set; }

    public static void Preload()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Static", "Shop.json");
        ShopData = JsonSerializer.Deserialize<ShopRoot>(File.ReadAllText(path))!;
    }
}

public sealed class ShopRoot
{
    public List<ShopOffer> Offers { get; set; } = [];
}

public sealed class ShopOffer
{
    public int RewardsCount { get; set; }
    public List<ShopReward> Rewards { get; set; } = [];
    public int Currency { get; set; }
    public int Cost { get; set; }
    public int Time { get; set; }
    public bool Claim { get; set; }
    public bool DailyOffer { get; set; }
    public int OldPrice { get; set; }
    public string Text { get; set; } = "None";
    public string Background { get; set; } = "None";
    public bool Processed { get; set; }
    public int TypeBenefit { get; set; }
    public int Benefit { get; set; }
    public bool OneTimeOffer { get; set; }
    public bool Claimed { get; set; }
}

public sealed class ShopReward
{
    public int ItemType { get; set; }
    public int Amount { get; set; }
    public int CsvID1 { get; set; }
    public int CsvID2 { get; set; }
    public int SkinID { get; set; }
}

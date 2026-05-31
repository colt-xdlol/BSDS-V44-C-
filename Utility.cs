using System.Text.Json;
using BSDS.Logic;

namespace BSDS;

public static class Utility
{
    public static void ParseFields(Dictionary<string, object?> fields)
    {
        Console.WriteLine();
        foreach (var (typeName, value) in fields)
            Console.WriteLine($"{typeName}: {value}");
        Console.WriteLine();
    }

    public static void DumpPacket(byte[] buffer, int packetId)
    {
        var packetName = LogicLaserMessageFactory.GetMessageName(packetId);
        if (Configuration.Settings.Blacklist.Contains(packetId) || buffer.Length == 0)
            return;

        var dir = Path.Combine($"HexDumpV{Configuration.Settings.DumpMajor}", packetName);
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{packetName}.bin");
        File.WriteAllBytes(path, buffer);
    }

    public static string[] GetContentUpdaterInfo()
    {
        var text = File.ReadAllText(Path.Combine("ContentUpdater", "lastversion.txt"));
        return text.Split("...");
    }

    public static string GetFingerprintData(string resourceSha)
    {
        var path = Path.Combine("ContentUpdater", "Update", resourceSha, "fingerprint.json");
        return JsonSerializer.Serialize(JsonSerializer.Deserialize<object>(File.ReadAllText(path)));
    }

    public static int[] GetRandomId()
    {
        return
        [
            Random.Shared.Next(10, 99),
            Random.Shared.Next(10_000_000, 99_999_999)
        ];
    }
}

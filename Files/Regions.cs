namespace BSDS.Files;

public static class Regions
{
    private static Dictionary<int, string>? _idToCode;
    private static Dictionary<string, int>? _codeToId;

    private static void EnsureLoaded()
    {
        if (_idToCode is not null) return;
        _idToCode = new Dictionary<int, string>();
        _codeToId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        var path = Path.Combine(AppContext.BaseDirectory, "Files", "assets", "csv_logic", "regions.csv");
        if (!File.Exists(path))
        {
            _idToCode[0] = "CA";
            _codeToId["CA"] = 0;
            return;
        }

        var lineIndex = 0;
        foreach (var line in File.ReadLines(path))
        {
            if (lineIndex++ <= 1) continue;
            var parts = line.Split(',');
            if (parts.Length == 0) continue;
            var code = parts[0].Trim();
            var id = lineIndex - 3;
            _idToCode[id] = code;
            _codeToId[code] = id;
        }
    }

    public static string GetRegionById(int regionId)
    {
        EnsureLoaded();
        return _idToCode!.TryGetValue(regionId, out var code) ? code : "CA";
    }

    public static int GetIdByRegion(string regionName)
    {
        EnsureLoaded();
        return _codeToId!.TryGetValue(regionName, out var id) ? id : 0;
    }
}

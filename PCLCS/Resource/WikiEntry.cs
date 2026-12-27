namespace PCLCS;

/// <summary>
/// MC 百科条目（PCL Lite 已移除内置词典以减小体积）。
/// </summary>
public class WikiEntry {
    public int Id;
    public string? ChineseName;
    public Dictionary<ResourcePlatforms, string> Slugs = [];
    public int Popularity;

    public static readonly Lazy<List<WikiEntry>> All = new(() => []);

    public override string ToString()
        => $"{Slugs.GetOrDefault(ResourcePlatforms.CurseForge)}&{Slugs.GetOrDefault(ResourcePlatforms.Modrinth)}|{Id}|{ChineseName}，浏览量 {Popularity}";
}

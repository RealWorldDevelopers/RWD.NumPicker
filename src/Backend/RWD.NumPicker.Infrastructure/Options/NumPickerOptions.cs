namespace RWD.NumPicker.Infrastructure.Options;

/// <summary>
/// Configuration options for external lottery data providers and caching.
/// </summary>
public sealed class NumPickerOptions
{
    public const string SectionName = "NumPicker";

    public SodaOptions Soda { get; set; } = new();
    public int CacheMinutes { get; set; } = 15;
    public Dictionary<string, string> FeedOverrides { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// Socrata Open Data API options.
/// </summary>
public sealed class SodaOptions
{
    public string? AppToken { get; set; }
}

using Newtonsoft.Json;

namespace Fluxer.Net;

/// <summary>
/// A page of the instance's community badge catalog.
/// </summary>
public class InstanceBadgesJson
{
    /// <summary>
    /// The version of the catalog. It changes whenever a badge is created, edited, deleted or moved.
    /// </summary>
    [JsonProperty("version")]
    public string Version { get; set; }

    /// <summary>
    /// The badges on this page.
    /// </summary>
    [JsonProperty("badges")]
    public InstanceBadgeJson[] Badges { get; set; } = Array.Empty<InstanceBadgeJson>();

    /// <summary>
    /// Pass this as <c>after</c> to get the next page, or null on the last page and for a lookup by IDs.
    /// </summary>
    [JsonProperty("next")]
    public string? Next { get; set; }
}

/// <inheritdoc />
public class InstanceBadgeJson : IInstanceBadge
{
    /// <inheritdoc />
    [JsonProperty("id")]
    public ulong Id { get; set; }

    /// <inheritdoc />
    [JsonProperty("name")]
    public string Name { get; set; }

    /// <inheritdoc />
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <inheritdoc />
    [JsonProperty("asset_url")]
    public string AssetUrl { get; set; }

    /// <inheritdoc />
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <inheritdoc />
    [JsonProperty("position")]
    public int Position { get; set; }
}


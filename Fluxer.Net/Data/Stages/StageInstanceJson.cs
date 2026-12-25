using Newtonsoft.Json;

namespace Fluxer.Net;

/// <inheritdoc />
public class StageInstanceJson : IStageInstance
{
    /// <inheritdoc />
    [JsonProperty("id")]
    public ulong Id { get; set; }

    /// <inheritdoc />
    [JsonProperty("guild_id")]
    public ulong GuildId { get; set; }

    /// <inheritdoc />
    [JsonProperty("channel_id")]
    public ulong ChannelId { get; set; }

    /// <inheritdoc />
    [JsonProperty("topic")]
    public string Topic { get; set; }

    /// <inheritdoc />
    [JsonProperty("privacy_level")]
    public StagePrivacyLevel PrivacyLevel { get; set; }

    /// <inheritdoc />
    [JsonProperty("discoverable_disabled")]
    public bool IsDiscoverableDisabled { get; set; }

    /// <inheritdoc />
    [JsonProperty("guild_scheduled_event_id")]
    public ulong? GuildScheduledEventId { get; set; }
}

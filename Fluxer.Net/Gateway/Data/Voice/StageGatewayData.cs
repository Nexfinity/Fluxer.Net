using Newtonsoft.Json;

namespace Fluxer.Net.Gateway;

/// <summary>
/// The counts of a stage channel.
/// </summary>
public class StageCountsGatewayData
{
    /// <summary>
    /// The guild the stage belongs to, or null when the counts came with the guild.
    /// </summary>
    [JsonProperty("guild_id")]
    public ulong? GuildId { get; set; }

    /// <summary>
    /// The stage channel.
    /// </summary>
    [JsonProperty("channel_id")]
    public ulong ChannelId { get; set; }

    /// <summary>
    /// Members in the audience.
    /// </summary>
    [JsonProperty("listener_count")]
    public int ListenerCount { get; set; }

    /// <summary>
    /// Speakers on the stage.
    /// </summary>
    [JsonProperty("speaker_count")]
    public int SpeakerCount { get; set; }

    /// <summary>
    /// Audience members with a raised hand.
    /// </summary>
    [JsonProperty("request_count")]
    public int RequestCount { get; set; }

    /// <summary>
    /// Whether speakers can share video.
    /// </summary>
    [JsonProperty("video_enabled")]
    public bool IsVideoEnabled { get; set; }
}

/// <summary>
/// A join to a busy stage channel that has to be sent again later.
/// </summary>
public class VoiceJoinQueuedGatewayData
{
    /// <summary>
    /// The guild the stage belongs to.
    /// </summary>
    [JsonProperty("guild_id")]
    public ulong GuildId { get; set; }

    /// <summary>
    /// The stage channel.
    /// </summary>
    [JsonProperty("channel_id")]
    public ulong ChannelId { get; set; }

    /// <summary>
    /// The milliseconds to wait before sending the join again.
    /// </summary>
    [JsonProperty("retry_after_ms")]
    public int RetryAfterMs { get; set; }
}

/// <summary>
/// A stage audience list the session subscribed to with <see cref="GuildSubscription.StageAudience"/> changed.
/// </summary>
public class StageAudienceListUpdateGatewayData
{
    /// <summary>
    /// The guild the stage belongs to.
    /// </summary>
    [JsonProperty("guild_id")]
    public ulong GuildId { get; set; }

    /// <summary>
    /// The stage channel.
    /// </summary>
    [JsonProperty("channel_id")]
    public ulong ChannelId { get; set; }

    /// <summary>
    /// Members in the audience.
    /// </summary>
    [JsonProperty("count")]
    public int Count { get; set; }

    /// <summary>
    /// The ranges of the list to replace, in order.
    /// </summary>
    [JsonProperty("ops")]
    public StageAudienceListOperation[] Operations { get; set; } = Array.Empty<StageAudienceListOperation>();
}

/// <summary>
/// Replaces one range of a stage audience list.
/// </summary>
public class StageAudienceListOperation
{
    /// <summary>
    /// The kind of operation, always <c>SYNC</c>.
    /// </summary>
    [JsonProperty("op")]
    public string Op { get; set; }

    /// <summary>
    /// The inclusive <c>[start, end]</c> range this operation replaces.
    /// </summary>
    [JsonProperty("range")]
    public int[] Range { get; set; } = Array.Empty<int>();

    /// <summary>
    /// The items that replace the range.
    /// </summary>
    [JsonProperty("items")]
    public StageAudienceListItem[] Items { get; set; } = Array.Empty<StageAudienceListItem>();
}

/// <summary>
/// One member in a stage audience list.
/// </summary>
public class StageAudienceListItem
{
    /// <summary>
    /// The audience member.
    /// </summary>
    [JsonProperty("user_id")]
    public ulong UserId { get; set; }

    /// <summary>
    /// The member's voice connection.
    /// </summary>
    [JsonProperty("connection_id")]
    public string ConnectionId { get; set; }

    /// <summary>
    /// False while the member has an open invite to speak.
    /// </summary>
    [JsonProperty("suppress")]
    public bool IsSuppressed { get; set; }

    /// <summary>
    /// When the member raised a hand or was invited, or null otherwise.
    /// </summary>
    [JsonProperty("request_to_speak_timestamp")]
    public DateTimeOffset? RequestToSpeakTimestamp { get; set; }

    /// <summary>
    /// Whether the member is a stage moderator.
    /// </summary>
    [JsonProperty("moderator")]
    public bool IsModerator { get; set; }

    /// <summary>
    /// The member's user, with only the fields Fluxer has cached.
    /// </summary>
    [JsonProperty("user")]
    public UserJson? User { get; set; }

    /// <summary>
    /// The member's nickname in the guild.
    /// </summary>
    [JsonProperty("nick")]
    public string? Nickname { get; set; }
}

internal class StageVoiceStatesSyncGatewayData
{
    [JsonProperty("guild_id")]
    public ulong GuildId { get; set; }

    [JsonProperty("channel_id")]
    public ulong ChannelId { get; set; }

    [JsonProperty("voice_states")]
    public VoiceStateGatewayData[] VoiceStates { get; set; } = Array.Empty<VoiceStateGatewayData>();
}

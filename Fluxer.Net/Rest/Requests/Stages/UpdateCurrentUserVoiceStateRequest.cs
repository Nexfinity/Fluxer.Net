using Fluxer.Net.Extensions;
using Newtonsoft.Json;

namespace Fluxer.Net.Rest;

/// <summary>
/// Changes the current user's role in a stage channel.
/// </summary>
public class UpdateCurrentUserVoiceStateRequest
{
    /// <summary>
    /// The ID of the stage channel the current user is in.
    /// </summary>
    [JsonProperty("channel_id")]
    [JsonConverter(typeof(StringUInt64Converter))]
    public ulong ChannelId { get; set; }

    /// <summary>
    /// True to move to the audience, false to become a speaker.
    /// </summary>
    [JsonProperty("suppress")]
    public bool? Suppress { get; set; }

    /// <summary>
    /// A time to raise a hand, or null to lower it or accept an invite.
    /// </summary>
    [JsonProperty("request_to_speak_timestamp")]
    public Optional<DateTimeOffset?> RequestToSpeakTimestamp { get; set; }
}

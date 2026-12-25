using Fluxer.Net.Extensions;
using Newtonsoft.Json;

namespace Fluxer.Net.Rest;

/// <summary>
/// Changes a member's role in a stage channel.
/// </summary>
public class UpdateUserVoiceStateRequest
{
    /// <summary>
    /// The ID of the stage channel the member is in.
    /// </summary>
    [JsonProperty("channel_id")]
    [JsonConverter(typeof(StringUInt64Converter))]
    public ulong ChannelId { get; set; }

    /// <summary>
    /// False to invite the member to speak, true to move the member to the audience.
    /// </summary>
    [JsonProperty("suppress")]
    public bool? Suppress { get; set; }
}

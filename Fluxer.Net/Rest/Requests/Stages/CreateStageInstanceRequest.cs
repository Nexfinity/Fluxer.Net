using Fluxer.Net.Extensions;
using Newtonsoft.Json;

namespace Fluxer.Net.Rest;

/// <summary>
/// Starts a stage in a stage channel.
/// </summary>
public class CreateStageInstanceRequest
{
    /// <summary>
    /// The ID of the stage channel.
    /// </summary>
    [JsonProperty("channel_id")]
    [JsonConverter(typeof(StringUInt64Converter))]
    public ulong ChannelId { get; set; }

    /// <summary>
    /// The topic of the stage, 1 to 120 characters.
    /// </summary>
    [JsonProperty("topic")]
    public string Topic { get; set; }

    /// <summary>
    /// Whether the start message mentions everyone who can view the channel.
    /// </summary>
    [JsonProperty("send_start_notification")]
    public bool? SendStartNotification { get; set; }
}

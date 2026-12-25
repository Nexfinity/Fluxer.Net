using Newtonsoft.Json;

namespace Fluxer.Net.Rest;

/// <summary>
/// Changes a live stage.
/// </summary>
public class UpdateStageInstanceRequest
{
    /// <summary>
    /// The new topic of the stage, 1 to 120 characters.
    /// </summary>
    [JsonProperty("topic")]
    public string? Topic { get; set; }
}

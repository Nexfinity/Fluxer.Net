using Fluxer.Net.Gateway;

namespace Fluxer.Net;

/// <summary>
/// A cached guild voice or stage channel.
/// </summary>
public class SocketStageChannel : SocketVoiceChannel, IStageChannel
{
    /// <summary>
    /// The live stage of the channel, or null when no stage is live.
    /// </summary>
    public StageInstance? StageInstance { get; internal set; }

    /// <summary>
    /// The latest counts of the stage, or null when none were received.
    /// </summary>
    public StageCountsGatewayData? Counts { get; internal set; }

    /// <summary>
    /// Whether a stage is live in the channel.
    /// </summary>
    public bool IsLive => StageInstance != null;

    internal SocketStageChannel(FluxerBaseClient client) : base(client)
    {

    }
}

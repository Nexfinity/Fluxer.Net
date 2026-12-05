namespace Fluxer.Net;

/// <summary>
/// A guild stage channel.
/// </summary>
public class StageChannel : VoiceChannel, IStageChannel
{
    internal StageChannel(FluxerBaseClient client) : base(client)
    {

    }
}
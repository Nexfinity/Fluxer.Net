namespace Fluxer.Net;

/// <summary>
/// A cached guild voice or stage channel.
/// </summary>
public class SocketStageChannel : SocketVoiceChannel, IStageChannel
{
    internal SocketStageChannel(FluxerBaseClient client) : base(client)
    {

    }
}
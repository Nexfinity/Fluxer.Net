namespace Fluxer.Net;

/// <summary>
/// A live event in a stage channel.
/// </summary>
public interface IStageInstance
{
    /// <summary>
    /// The id of the stage instance.
    /// </summary>
    ulong Id { get; }

    /// <summary>
    /// The id of the guild of the stage channel.
    /// </summary>
    ulong GuildId { get; }

    /// <summary>
    /// The id of the stage channel.
    /// </summary>
    ulong ChannelId { get; }

    /// <summary>
    /// The topic of the stage.
    /// </summary>
    string Topic { get; }

    /// <summary>
    /// Who can see and join the stage.
    /// </summary>
    StagePrivacyLevel PrivacyLevel { get; }

    /// <summary>
    /// Whether the stage is kept out of discovery.
    /// </summary>
    bool IsDiscoverableDisabled { get; }

    /// <summary>
    /// The id of the scheduled event of the stage, or null when it has none.
    /// </summary>
    ulong? GuildScheduledEventId { get; }
}

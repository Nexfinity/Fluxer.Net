namespace Fluxer.Net;

/// <summary>
/// Who can see and join a live stage.
/// </summary>
public enum StagePrivacyLevel
{
    /// <summary>
    /// Anyone can see the stage, a level Fluxer does not support.
    /// </summary>
    Public = 1,

    /// <summary>
    /// Only members who can view the channel can see and join the stage.
    /// </summary>
    GuildOnly = 2,
}

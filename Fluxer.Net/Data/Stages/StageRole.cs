namespace Fluxer.Net;

/// <summary>
/// What a member can do in a stage channel.
/// </summary>
public enum StageRole
{
    /// <summary>
    /// The member listens in the audience.
    /// </summary>
    Audience,

    /// <summary>
    /// The member is in the audience with a raised hand.
    /// </summary>
    RaisedHand,

    /// <summary>
    /// The member is in the audience and has an open invite to speak.
    /// </summary>
    Invited,

    /// <summary>
    /// The member can publish audio and video.
    /// </summary>
    Speaker,
}

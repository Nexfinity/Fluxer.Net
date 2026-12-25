namespace Fluxer.Net;

/// <summary>
/// The type of a message, including regular messages and system messages.
/// </summary>
public enum MessageType
{
    /// <summary>
    /// A regular user-generated message.
    /// </summary>
    Default = 0,

    /// <summary>
    /// System message indicating a recipient was added to a group DM or thread.
    /// </summary>
    RecipientAdd = 1,

    /// <summary>
    /// System message indicating a recipient was removed from a group DM or thread.
    /// </summary>
    RecipientRemove = 2,

    /// <summary>
    /// System message indicating a call was started.
    /// </summary>
    Call = 3,

    /// <summary>
    /// System message indicating the channel name was changed.
    /// </summary>
    ChannelNameChange = 4,

    /// <summary>
    /// System message indicating the channel icon was changed.
    /// </summary>
    ChannelIconChange = 5,

    /// <summary>
    /// System message indicating a message was pinned.
    /// </summary>
    ChannelPinnedMessage = 6,

    /// <summary>
    /// System message indicating a user joined the guild.
    /// </summary>
    UserJoin = 7,

    /// <summary>
    /// Message for when a new channel subscription is added.
    /// </summary>
    ChannelFollowAdded = 12,

    /// <summary>
    /// System message indicating a thread was created from the message.
    /// </summary>
    ThreadCreated = 18,

    /// <summary>
    /// A message that is a reply to another message.
    /// </summary>
    Reply = 19,

    /// <summary>
    /// The message that started the thread.
    /// </summary>
    ThreadStarterMessage = 21,

    /// <summary>
    /// System message indicating a stage started.
    /// </summary>
    StageStart = 27,

    /// <summary>
    /// System message indicating a stage ended.
    /// </summary>
    StageEnd = 28,

    /// <summary>
    /// System message indicating a member became a stage speaker.
    /// </summary>
    StageSpeaker = 29,

    /// <summary>
    /// System message indicating a member raised a hand in a stage.
    /// </summary>
    StageRaiseHand = 30,

    /// <summary>
    /// System message indicating the topic of a stage changed.
    /// </summary>
    StageTopic = 31,

    /// <summary>
    /// System message.
    /// </summary>
    SystemMessage = 99,
}

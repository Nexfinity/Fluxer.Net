namespace Fluxer.Net;

/// <inheritdoc />
public class Channel : PartialChannel, IChannel
{
    /// <inheritdoc />
    public ulong? GuildId { get; internal set; }

    /// <inheritdoc />
    public string? Topic { get; private set; }

    /// <inheritdoc />
    public string? IconHash { get; private set; }

    /// <inheritdoc />
    public string? Url { get; private set; }

    /// <inheritdoc />
    public ulong? ParentId { get; private set; }

    /// <inheritdoc />
    public int? Position { get; private set; }

    /// <inheritdoc />
    public ulong? OwnerId { get; private set; }

    /// <inheritdoc />
    public HashSet<ulong>? RecipientIds { get; private set; }

    /// <inheritdoc />
    public bool IsNsfw { get; private set; }

    /// <inheritdoc />
    public int? RateLimitPerUser { get; private set; }

    /// <inheritdoc />
    public ThreadMetadata? ThreadMetadata { get; set; }

    /// <inheritdoc />
    public int? Bitrate { get; private set; }

    /// <inheritdoc />
    public int? VoiceConnectionLimit { get; set; }

    /// <inheritdoc />
    public int? UserLimit { get; private set; }

    /// <inheritdoc />
    public string? RtcRegion { get; private set; }

    /// <summary>
    /// Whether voice calls connect participants directly, without a voice server.
    /// </summary>
    public bool RtcP2P { get; private set; }

    /// <summary>
    /// How a forum's tag search combines several picked tags.
    /// </summary>
    public ForumTagMatchSetting? DefaultTagSetting { get; private set; }

    /// <inheritdoc />
    public ulong? LastMessageId { get; internal set; }

    /// <inheritdoc />
    public DateTimeOffset? LastPinAt { get; internal set; }

    /// <inheritdoc />
    public IEnumerable<PermissionOverwrite>? PermissionOverwrites { get; private set; }

    /// <inheritdoc />
    public Dictionary<string, string>? Nicknames { get; private set; }

    /// <inheritdoc />
    public GuildContentWarning? ContentWarningLevel { get; private set; }

    /// <inheritdoc />
    public string? ContentWarningText { get; private set; }

    /// <inheritdoc />
    public bool IsSoftDeleted { get; private set; }

    /// <inheritdoc />
    public DateTimeOffset? IndexedAt { get; private set; }

    /// <inheritdoc />
    public ThreadMember? ThreadMember { get; private set; }

    /// <inheritdoc />
    public ChannelFlags Flags { get; private set; }

    /// <inheritdoc />
    public ForumTag[]? ForumTags { get; private set; }

    /// <inheritdoc />
    public ulong[]? AppliedTags { get; private set; }

    /// <inheritdoc />
    public ForumReactionEmoji? DefaultReactionEmoji { get; private set; }

    /// <inheritdoc />
    public ForumSortOrder? DefaultSortOrder { get; private set; }

    /// <inheritdoc />
    public ForumLayout? DefaultLayout { get; private set; }

    /// <inheritdoc />
    public ThreadArchiveDuration? DefaultAutoArchiveDuration { get; private set; }

    /// <inheritdoc />
    public int? DefaultRateLimitPerUser { get; private set; }

    /// <summary>
    /// Approximate number of thread members, capped at 50.
    /// </summary>
    public int? MemberCount { get; internal set; }

    /// <summary>
    /// IDs of the most recently joined members of a forum or media post, newest first.
    /// </summary>
    public ulong[]? MemberIdsPreview { get; internal set; }

    /// <summary>
    /// Messages in the thread, excluding the starter and deleted messages.
    /// </summary>
    public int? MessageCount { get; internal set; }

    /// <summary>
    /// Messages ever sent in the thread, never decremented.
    /// </summary>
    public int? TotalMessageSent { get; internal set; }

    IEnumerable<IPermissionOverwrite>? IChannel.PermissionOverwrites => PermissionOverwrites;

    IThreadMetadata? IChannel.ThreadMetadata => ThreadMetadata;

    IThreadMember? IChannel.ThreadMember => ThreadMember;

    IForumTag[]? IChannel.ForumTags => ForumTags;

    /// <summary>
    /// Whether channels of the given type can hold messages.
    /// </summary>
    static public bool TextableTypes(ChannelType type)
    {
        switch (type)
        {
            case ChannelType.DM:
            case ChannelType.DMPersonalNotes:
            case ChannelType.Group:
            case ChannelType.GuildNews:
            case ChannelType.GuildStageVoice:
            case ChannelType.GuildText:
            case ChannelType.GuildVoice:
            case ChannelType.NewsThread:
            case ChannelType.PrivateThread:
            case ChannelType.PublicThread:
                return true;
        }

        return false;
    }

    internal Channel Clone() => MemberwiseClone() as Channel;

    internal Channel(FluxerBaseClient client) : base(client)
    {

    }

    /// <summary>
    /// Creates a channel of the type given in the JSON.
    /// </summary>
    public static Channel Create(FluxerBaseClient client, ChannelJson json)
    {
        Channel data = null;

        switch (json.Type)
        {
            case ChannelType.GuildText:
                {
                    data = new TextChannel(client);
                }
                break;
            case ChannelType.NewsThread:
            case ChannelType.PublicThread:
            case ChannelType.PrivateThread:
                {
                    data = new ThreadChannel(client)
                    {
                        ThreadType = ThreadChannel.GetThreadType(json.Type)
                    };
                }
                break;
            case ChannelType.GuildNews:
                {
                    data = new NewsChannel(client);
                }
                break;
            case ChannelType.GuildVoice:
                {
                    data = new VoiceChannel(client);
                }
                break;
            case ChannelType.GuildStageVoice:
                {
                    data = new StageChannel(client);
                }
                break;
            case ChannelType.DM:
                {
                    data = new DMChannel(client);
                }
                break;
            case ChannelType.DMPersonalNotes:
                {
                    data = new SavedNotesChannel(client);
                }
                break;
            case ChannelType.Group:
                {
                    data = new GroupChannel(client);
                }
                break;
            case ChannelType.GuildCategory:
                {
                    data = new CategoryChannel(client);
                }
                break;
            case ChannelType.GuildLink:
                {
                    data = new LinkChannel(client);
                }
                break;
            case ChannelType.GuildForum:
                {
                    data = new ForumChannel(client);
                }
                break;
            case ChannelType.GuildMedia:
                {
                    data = new MediaChannel(client);
                }
                break;
            default:
                {
                    data = new Channel(client);
                }
                break;
        }
        data.Update(json);
        return data;
    }

    internal void SetThreadMember(ThreadMemberJson json)
        => ThreadMember = ThreadMember.Create(Client, json);

    internal virtual void Update(ChannelJson json)
    {
        base.Update(json);
        GuildId = json.GuildId;
        Topic = json.Topic;
        IconHash = json.IconHash;
        Url = json.Url;
        ParentId = json.ParentId;
        Position = json.Position;
        OwnerId = json.OwnerId;
        RecipientIds = json.RecipientIds;
        IsNsfw = json.IsNsfw;
        RateLimitPerUser = json.RateLimitPerUser;
        if (json.ThreadMetadata != null)
            ThreadMetadata = ThreadMetadata.Create(Client, json.ThreadMetadata);

        Bitrate = json.Bitrate;
        VoiceConnectionLimit = json.VoiceConnectionLimit;
        UserLimit = json.UserLimit;
        RtcRegion = json.RtcRegion;
        RtcP2P = json.RtcP2P ?? RtcP2P;
        DefaultTagSetting = json.DefaultTagSetting ?? DefaultTagSetting;
        LastMessageId = json.LastMessageId;
        LastPinAt = json.LastPinAt;
        if (json.PermissionOverwrites != null)
            PermissionOverwrites = json.PermissionOverwrites.Select(x => PermissionOverwrite.Create(Client, x)).ToList();

        Nicknames = json.Nicknames;
        ContentWarningLevel = json.ContentWarningLevel;
        ContentWarningText = json.ContentWarningText;
        IsSoftDeleted = json.IsSoftDeleted;
        IndexedAt = json.IndexedAt;
        if (json.ThreadMember != null)
            ThreadMember = ThreadMember.Create(Client, json.ThreadMember);
        Flags = json.Flags;
        if (json.ForumTags != null)
            ForumTags = json.ForumTags.Select(x => ForumTag.Create(Client, x, Id)).ToArray();
        AppliedTags = json.AppliedTags;
        DefaultReactionEmoji = json.DefaultReactionEmoji;
        DefaultSortOrder = json.DefaultSortOrder;
        DefaultLayout = json.DefaultLayout;
        DefaultAutoArchiveDuration = json.DefaultAutoArchiveDuration;
        DefaultRateLimitPerUser = json.DefaultRateLimitPerUser;
        MemberCount = json.MemberCount ?? MemberCount;
        MemberIdsPreview = json.MemberIdsPreview ?? MemberIdsPreview;
        MessageCount = json.MessageCount ?? MessageCount;
        TotalMessageSent = json.TotalMessageSent ?? TotalMessageSent;
    }
}

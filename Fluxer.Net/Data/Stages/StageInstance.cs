namespace Fluxer.Net;

/// <inheritdoc />
public class StageInstance : Entity, IStageInstance
{
    /// <inheritdoc />
    public ulong Id { get; private set; }

    /// <inheritdoc />
    public ulong GuildId { get; private set; }

    /// <inheritdoc />
    public ulong ChannelId { get; private set; }

    /// <inheritdoc />
    public string Topic { get; private set; }

    /// <inheritdoc />
    public StagePrivacyLevel PrivacyLevel { get; private set; }

    /// <inheritdoc />
    public bool IsDiscoverableDisabled { get; private set; }

    /// <inheritdoc />
    public ulong? GuildScheduledEventId { get; private set; }

    internal StageInstance(FluxerBaseClient client) : base(client)
    {

    }

    /// <summary>
    /// Creates a stage instance from JSON.
    /// </summary>
    public static StageInstance Create(FluxerBaseClient client, StageInstanceJson json)
    {
        StageInstance data = new StageInstance(client);
        data.Update(json);
        return data;
    }

    internal StageInstance Snapshot() => (StageInstance)MemberwiseClone();

    internal void Update(StageInstanceJson json)
    {
        Id = json.Id;
        GuildId = json.GuildId;
        ChannelId = json.ChannelId;
        Topic = json.Topic;
        PrivacyLevel = json.PrivacyLevel;
        IsDiscoverableDisabled = json.IsDiscoverableDisabled;
        GuildScheduledEventId = json.GuildScheduledEventId;
    }
}

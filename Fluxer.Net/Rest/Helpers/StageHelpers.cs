using Fluxer.Net.Rest;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Fluxer.Net;
#pragma warning restore IDE0130 // Namespace does not match folder structure

/// <summary>
/// Http methods for stage channels.
/// </summary>
public static class StageHelpers
{
    /// <inheritdoc cref="FluxerApiClient.CreateStageInstanceAsync(ulong, string, bool, RequestOptions?)" />
    public static Task<StageInstance> StartStageAsync(this IStageChannel channel, string topic, bool sendStartNotification = false, RequestOptions? options = null)
        => ((Channel)channel).Client.Rest.CreateStageInstanceAsync(channel.Id, topic, sendStartNotification, options);

    /// <inheritdoc cref="FluxerApiClient.GetStageInstanceAsync(ulong, RequestOptions?)" />
    public static Task<StageInstance?> GetStageInstanceAsync(this IStageChannel channel, RequestOptions? options = null)
        => ((Channel)channel).Client.Rest.GetStageInstanceAsync(channel.Id, options);

    /// <inheritdoc cref="FluxerApiClient.ModifyStageInstanceAsync(ulong, string, RequestOptions?)" />
    public static Task<StageInstance> ModifyStageAsync(this IStageChannel channel, string topic, RequestOptions? options = null)
        => ((Channel)channel).Client.Rest.ModifyStageInstanceAsync(channel.Id, topic, options);

    /// <inheritdoc cref="FluxerApiClient.DeleteStageInstanceAsync(ulong, bool, RequestOptions?)" />
    public static Task EndStageAsync(this IStageChannel channel, bool disconnectAll = false, RequestOptions? options = null)
        => ((Channel)channel).Client.Rest.DeleteStageInstanceAsync(channel.Id, disconnectAll, options);

    /// <inheritdoc cref="FluxerApiClient.ModifyStageInstanceAsync(ulong, string, RequestOptions?)" />
    public static Task<StageInstance> ModifyAsync(this StageInstance instance, string topic, RequestOptions? options = null)
        => instance.Client.Rest.ModifyStageInstanceAsync(instance.ChannelId, topic, options);

    /// <inheritdoc cref="FluxerApiClient.DeleteStageInstanceAsync(ulong, bool, RequestOptions?)" />
    public static Task DeleteAsync(this StageInstance instance, bool disconnectAll = false, RequestOptions? options = null)
        => instance.Client.Rest.DeleteStageInstanceAsync(instance.ChannelId, disconnectAll, options);

    /// <summary>
    /// Raises the current user's hand in the stage channel.
    /// </summary>
    public static Task RaiseHandAsync(this IStageChannel channel, RequestOptions? options = null)
        => ModifySelfAsync(channel, null, DateTimeOffset.UtcNow, options);

    /// <summary>
    /// Lowers the current user's hand in the stage channel, or accepts an open invite to speak.
    /// </summary>
    public static Task LowerHandAsync(this IStageChannel channel, RequestOptions? options = null)
        => ModifySelfAsync(channel, null, Optional.Some<DateTimeOffset?>(null), options);

    /// <summary>
    /// Makes the current user a speaker in the stage channel.
    /// </summary>
    public static Task BecomeSpeakerAsync(this IStageChannel channel, RequestOptions? options = null)
        => ModifySelfAsync(channel, false, Optional.None<DateTimeOffset?>(), options);

    /// <summary>
    /// Moves the current user to the audience of the stage channel.
    /// </summary>
    public static Task MoveToAudienceAsync(this IStageChannel channel, RequestOptions? options = null)
        => ModifySelfAsync(channel, true, Optional.None<DateTimeOffset?>(), options);

    /// <summary>
    /// Invites a member to speak in the stage channel, or makes a bot a speaker.
    /// </summary>
    public static Task InviteToSpeakAsync(this IStageChannel channel, ulong userId, RequestOptions? options = null)
        => ((Channel)channel).Client.Rest.ModifyUserVoiceStateAsync(GuildOf(channel), userId, channel.Id, false, options);

    /// <summary>
    /// Moves a member to the audience of the stage channel.
    /// </summary>
    public static Task MoveToAudienceAsync(this IStageChannel channel, ulong userId, RequestOptions? options = null)
        => ((Channel)channel).Client.Rest.ModifyUserVoiceStateAsync(GuildOf(channel), userId, channel.Id, true, options);

    /// <summary>
    /// Reads a member's voice state from Fluxer and updates the cache with it.
    /// </summary>
    /// <remarks>
    /// The gateway does not report who is in the audience of a stage channel, so a cached member can look like they are not in voice.
    /// </remarks>
    /// <returns>The cached voice state, or null when the member is not in voice or is not cached.</returns>
    public static async Task<SocketVoiceState?> FetchVoiceStateAsync(this SocketGuild guild, ulong userId, RequestOptions? options = null)
    {
        FluxerClient client = (FluxerClient)guild.Client;
        VoiceStateJson? json = await client.Rest.GetUserVoiceStateJsonAsync(guild.Id, userId, options);
        return client.Gateway.CacheVoiceState(guild, userId, json);
    }

    private static Task ModifySelfAsync(IStageChannel channel, bool? suppress, Optional<DateTimeOffset?> timestamp, RequestOptions? options)
        => ((Channel)channel).Client.Rest.ModifyCurrentUserVoiceStateAsync(GuildOf(channel), new UpdateCurrentUserVoiceStateRequest
        {
            ChannelId = channel.Id,
            Suppress = suppress,
            RequestToSpeakTimestamp = timestamp
        }, options);

    private static ulong GuildOf(IStageChannel channel) => ((Channel)channel).GuildId!.Value;
}

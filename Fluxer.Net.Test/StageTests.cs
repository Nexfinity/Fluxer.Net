using Fluxer.Net.Gateway;
using Fluxer.Net.Rest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Fluxer.Net.Test;

public class StageTests
{
    private const string InstanceJson =
        "{\"id\":\"50\",\"guild_id\":\"10\",\"channel_id\":\"4\",\"topic\":\"Q and A\",\"privacy_level\":2,\"discoverable_disabled\":true,\"guild_scheduled_event_id\":null}";

    private static (FluxerClient Client, RecordingHandler Handler) CreateRest(params string[] responses)
    {
        RecordingHandler handler = new(responses.Length == 0 ? new[] { "{}" } : responses);
        return (new FluxerClient("Bot test", RecordingHandler.Config(new HttpClient(handler))), handler);
    }

    private static (FluxerClient Client, SocketStageChannel Stage) CreateGateway()
    {
        FluxerClient client = new("Bot test");
        SocketGuild guild = new(client);
        guild.Update(new GuildJson { Id = 10, Name = "Test" });
        client.Gateway.Guilds[10] = guild;
        Channel stage = SocketChannel.Create(client, new ChannelJson { Id = 4, GuildId = 10, Type = ChannelType.GuildStageVoice }, guild);
        client.Gateway.Channels[4] = stage;
        guild.Channels[4] = stage;
        client.Gateway.CurrentUser = SocketCurrentUser.Create(client, new UserJson { Id = 1, Username = "bot" });
        return (client, (SocketStageChannel)stage);
    }

    private static string Dispatch(string name, string data) => $"{{\"op\":0,\"t\":\"{name}\",\"s\":1,\"d\":{data}}}";

    private static string Path(string url, string from) => url.Substring(url.IndexOf(from, StringComparison.Ordinal));

    private static string VoiceStateData(ulong userId, string connection, bool suppress, string timestamp)
        => $"{{\"guild_id\":\"10\",\"channel_id\":\"4\",\"user_id\":\"{userId}\",\"session_id\":\"s{userId}\",\"connection_id\":\"{connection}\",\"suppress\":{(suppress ? "true" : "false")}," +
           $"\"request_to_speak_timestamp\":{timestamp},\"member\":{{\"guild_id\":\"10\",\"user\":{{\"id\":\"{userId}\",\"username\":\"u{userId}\"}},\"roles\":[],\"joined_at\":\"2025-01-01T00:00:00Z\"}}}}";

    [Test]
    public async Task StartingAStageSendsTheTopicAndReturnsTheInstance()
    {
        (FluxerClient client, RecordingHandler handler) = CreateRest(InstanceJson);

        StageInstance instance = await client.Rest.CreateStageInstanceAsync(4, "Q and A", true);

        (HttpMethod method, string url, string body) = handler.Requests.Single();
        JObject sent = JObject.Parse(body);
        Assert.Multiple(() =>
        {
            Assert.That(method, Is.EqualTo(HttpMethod.Post));
            Assert.That(Path(url, "/stage-instances"), Is.EqualTo("/stage-instances"));
            Assert.That(sent["channel_id"]!.Value<string>(), Is.EqualTo("4"));
            Assert.That(sent["topic"]!.Value<string>(), Is.EqualTo("Q and A"));
            Assert.That(sent["send_start_notification"]!.Value<bool>(), Is.True);
            Assert.That(instance.Id, Is.EqualTo(50));
            Assert.That(instance.ChannelId, Is.EqualTo(4));
            Assert.That(instance.Topic, Is.EqualTo("Q and A"));
            Assert.That(instance.PrivacyLevel, Is.EqualTo(StagePrivacyLevel.GuildOnly));
            Assert.That(instance.IsDiscoverableDisabled, Is.True);
        });
    }

    [Test]
    public async Task StartingAStageLeavesTheNotificationOutByDefault()
    {
        (FluxerClient client, RecordingHandler handler) = CreateRest(InstanceJson);

        await client.Rest.CreateStageInstanceAsync(4, "Q and A");

        Assert.That(JObject.Parse(handler.Requests.Single().Body)["send_start_notification"], Is.Null);
    }

    [Test]
    public async Task StageInstanceRoutesUseTheChannelId()
    {
        (FluxerClient client, RecordingHandler handler) = CreateRest(InstanceJson);

        await client.Rest.GetStageInstanceAsync(4);
        await client.Rest.ModifyStageInstanceAsync(4, "New topic");
        await client.Rest.DeleteStageInstanceAsync(4);
        await client.Rest.DeleteStageInstanceAsync(4, true);

        Assert.Multiple(() =>
        {
            Assert.That(handler.Requests.Select(x => (x.Method, Path(x.Url, "/stage-instances"))), Is.EqualTo(new[]
            {
                (HttpMethod.Get, "/stage-instances/4"),
                (HttpMethod.Patch, "/stage-instances/4"),
                (HttpMethod.Delete, "/stage-instances/4"),
                (HttpMethod.Delete, "/stage-instances/4?disconnect_all=true")
            }));
            Assert.That(handler.Requests[1].Body, Is.EqualTo("{\"topic\":\"New topic\"}"));
        });
    }

    [Test]
    public async Task VoiceStateRoutesReadAndChangeStageRoles()
    {
        (FluxerClient client, RecordingHandler handler) = CreateRest(VoiceStateData(5, "c5", true, "\"2026-01-01T00:00:00Z\""));

        VoiceState? own = await client.Rest.GetCurrentUserVoiceStateAsync(10);
        await client.Rest.GetUserVoiceStateAsync(10, 5);
        await client.Rest.ModifyUserVoiceStateAsync(10, 5, 4, false);

        Assert.Multiple(() =>
        {
            Assert.That(handler.Requests.Select(x => (x.Method, Path(x.Url, "/guilds"))), Is.EqualTo(new[]
            {
                (HttpMethod.Get, "/guilds/10/voice-states/@me"),
                (HttpMethod.Get, "/guilds/10/voice-states/5"),
                (HttpMethod.Patch, "/guilds/10/voice-states/5")
            }));
            Assert.That(handler.Requests[2].Body, Is.EqualTo("{\"channel_id\":\"4\",\"suppress\":false}"));
            Assert.That(own!.StageRole, Is.EqualTo(StageRole.RaisedHand));
            Assert.That(own.RequestToSpeakTimestamp, Is.EqualTo(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)));
        });
    }

    [Test]
    public async Task StageChannelHelpersSendTheMatchingVoiceStateChange()
    {
        (FluxerClient client, RecordingHandler handler) = CreateRest();
        SocketGuild guild = new(client);
        guild.Update(new GuildJson { Id = 10, Name = "Test" });
        IStageChannel stage = (IStageChannel)SocketChannel.Create(client, new ChannelJson { Id = 4, GuildId = 10, Type = ChannelType.GuildStageVoice }, guild);

        await stage.RaiseHandAsync();
        await stage.LowerHandAsync();
        await stage.BecomeSpeakerAsync();
        await stage.MoveToAudienceAsync();
        await stage.InviteToSpeakAsync(5);
        await stage.MoveToAudienceAsync(5);

        JObject[] bodies = handler.Requests.Select(x => JObject.Parse(x.Body)).ToArray();
        Assert.Multiple(() =>
        {
            Assert.That(handler.Requests.Select(x => Path(x.Url, "/guilds")), Is.EqualTo(new[]
            {
                "/guilds/10/voice-states/@me", "/guilds/10/voice-states/@me", "/guilds/10/voice-states/@me", "/guilds/10/voice-states/@me",
                "/guilds/10/voice-states/5", "/guilds/10/voice-states/5"
            }));
            Assert.That(bodies[0]["request_to_speak_timestamp"]!.Type, Is.EqualTo(JTokenType.Date).Or.EqualTo(JTokenType.String));
            Assert.That(bodies[0]["suppress"], Is.Null);
            Assert.That(bodies[1].ContainsKey("request_to_speak_timestamp"), Is.True);
            Assert.That(bodies[1]["request_to_speak_timestamp"]!.Type, Is.EqualTo(JTokenType.Null));
            Assert.That(bodies[2]["suppress"]!.Value<bool>(), Is.False);
            Assert.That(bodies[2].ContainsKey("request_to_speak_timestamp"), Is.False);
            Assert.That(bodies[3]["suppress"]!.Value<bool>(), Is.True);
            Assert.That(bodies[4]["suppress"]!.Value<bool>(), Is.False);
            Assert.That(bodies[5]["suppress"]!.Value<bool>(), Is.True);
        });
    }

    [TestCase(true, "null", StageRole.Audience)]
    [TestCase(true, "\"2026-01-01T00:00:00Z\"", StageRole.RaisedHand)]
    [TestCase(false, "\"2026-01-01T00:00:00Z\"", StageRole.Invited)]
    [TestCase(false, "null", StageRole.Speaker)]
    public void StageRoleFollowsSuppressAndTheTimestamp(bool suppress, string timestamp, StageRole expected)
    {
        VoiceStateJson json = JsonConvert.DeserializeObject<VoiceStateJson>(VoiceStateData(5, "c5", suppress, timestamp), FluxerClient._restSerializer)!;

        Assert.That(VoiceState.Create(new FluxerClient("Bot test"), json).StageRole, Is.EqualTo(expected));
    }

    [Test]
    public void StageInstanceEventsKeepTheChannelUpToDate()
    {
        (FluxerClient client, SocketStageChannel stage) = CreateGateway();
        StageInstance? created = null;
        (string? Before, string After)? updated = null;
        StageInstance? deleted = null;
        client.Gateway.StageInstanceCreated += instance => created = instance;
        client.Gateway.StageInstanceUpdated += (before, after) => updated = (before?.Topic, after.Topic);
        client.Gateway.StageInstanceDeleted += instance => deleted = instance;

        client.Gateway.GatewayMessageHandler(Dispatch("STAGE_INSTANCE_CREATE", InstanceJson));
        bool liveAfterCreate = stage.IsLive;
        client.Gateway.GatewayMessageHandler(Dispatch("STAGE_INSTANCE_UPDATE", InstanceJson.Replace("Q and A", "Round two")));
        string? topicAfterUpdate = stage.StageInstance?.Topic;
        client.Gateway.GatewayMessageHandler(Dispatch("STAGE_INSTANCE_DELETE", InstanceJson.Replace("Q and A", "Round two")));

        Assert.Multiple(() =>
        {
            Assert.That(created?.Topic, Is.EqualTo("Q and A"));
            Assert.That(liveAfterCreate, Is.True);
            Assert.That(updated, Is.EqualTo(("Q and A", "Round two")));
            Assert.That(topicAfterUpdate, Is.EqualTo("Round two"));
            Assert.That(deleted?.Id, Is.EqualTo(50));
            Assert.That(stage.IsLive, Is.False);
        });
    }

    [Test]
    public void StageCountsAreKeptOnTheChannel()
    {
        (FluxerClient client, SocketStageChannel stage) = CreateGateway();
        StageCountsGatewayData? raised = null;
        client.Gateway.StageCountsUpdated += counts => raised = counts;

        client.Gateway.GatewayMessageHandler(Dispatch("STAGE_COUNTS_UPDATE",
            "{\"guild_id\":\"10\",\"channel_id\":\"4\",\"listener_count\":120,\"speaker_count\":3,\"request_count\":7,\"video_enabled\":true}"));

        Assert.Multiple(() =>
        {
            Assert.That(raised?.GuildId, Is.EqualTo(10));
            Assert.That(stage.Counts?.ListenerCount, Is.EqualTo(120));
            Assert.That(stage.Counts?.SpeakerCount, Is.EqualTo(3));
            Assert.That(stage.Counts?.RequestCount, Is.EqualTo(7));
            Assert.That(stage.Counts?.IsVideoEnabled, Is.True);
        });
    }

    [Test]
    public void AVoiceStatesSyncReplacesEveryStateButTheBotsOwn()
    {
        (FluxerClient client, SocketStageChannel stage) = CreateGateway();
        SocketStageChannel? synced = null;
        client.Gateway.StageVoiceStatesSynced += channel => synced = channel;
        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_STATE_UPDATE", VoiceStateData(1, "own", true, "null")));
        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_STATE_UPDATE", VoiceStateData(5, "old", false, "null")));

        client.Gateway.GatewayMessageHandler(Dispatch("STAGE_VOICE_STATES_SYNC",
            $"{{\"guild_id\":\"10\",\"channel_id\":\"4\",\"voice_states\":[{VoiceStateData(6, "new", false, "null")}]}}"));

        SocketGuild guild = client.Gateway.Guilds[10];
        Assert.Multiple(() =>
        {
            Assert.That(synced, Is.SameAs(stage));
            Assert.That(stage.VoiceStates.Keys, Is.EquivalentTo(new[] { "own", "new" }));
            Assert.That(stage.VoiceStates["new"].StageRole, Is.EqualTo(StageRole.Speaker));
            Assert.That(guild.Members[5].VoiceStates, Is.Empty);
            Assert.That(guild.Members[6].VoiceStates.Keys, Is.EquivalentTo(new[] { "new" }));
        });
    }

    private static (FluxerClient Client, SocketGuild Guild, SocketStageChannel Stage) CreateFetching(string response, System.Net.HttpStatusCode status)
    {
        FluxerClient client = new("Bot test", RecordingHandler.Config(new HttpClient(new RecordingHandler(response, status))));
        SocketGuild guild = new(client);
        guild.Update(new GuildJson { Id = 10, Name = "Test" });
        client.Gateway.Guilds[10] = guild;
        Channel stage = SocketChannel.Create(client, new ChannelJson { Id = 4, GuildId = 10, Type = ChannelType.GuildStageVoice }, guild);
        client.Gateway.Channels[4] = stage;
        guild.Channels[4] = stage;
        return (client, guild, (SocketStageChannel)stage);
    }

    [Test]
    public async Task FetchingAVoiceStateCachesAnAudienceMember()
    {
        (_, SocketGuild guild, SocketStageChannel stage) = CreateFetching(VoiceStateData(5, "c5", true, "null"), System.Net.HttpStatusCode.OK);

        SocketVoiceState? state = await guild.FetchVoiceStateAsync(5);

        Assert.Multiple(() =>
        {
            Assert.That(state?.StageRole, Is.EqualTo(StageRole.Audience));
            Assert.That(state?.Channel, Is.SameAs(stage));
            Assert.That(guild.Members[5].VoiceStates.Keys, Is.EquivalentTo(new[] { "c5" }));
            Assert.That(stage.VoiceStates.Keys, Is.EquivalentTo(new[] { "c5" }));
        });
    }

    [Test]
    public async Task FetchingAMissingVoiceStateDropsTheCachedAudienceMember()
    {
        (FluxerClient client, SocketGuild guild, SocketStageChannel stage) = CreateFetching(
            "{\"code\":\"UNKNOWN_VOICE_STATE\",\"message\":\"Unknown voice state\"}", System.Net.HttpStatusCode.NotFound);
        client.Gateway.CacheVoiceState(guild, 5, JsonConvert.DeserializeObject<VoiceStateJson>(VoiceStateData(5, "c5", true, "null")));

        SocketVoiceState? state = await guild.FetchVoiceStateAsync(5);

        Assert.Multiple(() =>
        {
            Assert.That(state, Is.Null);
            Assert.That(guild.Members[5].VoiceStates, Is.Empty);
            Assert.That(stage.VoiceStates, Is.Empty);
        });
    }

    [Test]
    public void AudienceListAndQueuedJoinEventsHandOverTheirData()
    {
        (FluxerClient client, _) = CreateGateway();
        StageAudienceListUpdateGatewayData? list = null;
        VoiceJoinQueuedGatewayData? queued = null;
        client.Gateway.StageAudienceListUpdated += data => list = data;
        client.Gateway.VoiceJoinQueued += data => queued = data;

        client.Gateway.GatewayMessageHandler(Dispatch("STAGE_AUDIENCE_LIST_UPDATE",
            "{\"guild_id\":\"10\",\"channel_id\":\"4\",\"count\":2,\"ops\":[{\"op\":\"SYNC\",\"range\":[0,99],\"items\":[" +
            "{\"user_id\":\"5\",\"connection_id\":\"c5\",\"suppress\":true,\"request_to_speak_timestamp\":\"2026-01-01T00:00:00Z\",\"moderator\":true,\"user\":{\"username\":\"u5\"},\"nick\":\"Five\"}," +
            "{\"user_id\":\"6\",\"connection_id\":\"c6\",\"suppress\":true,\"user\":{}}]}]}"));
        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_JOIN_QUEUED", "{\"guild_id\":\"10\",\"channel_id\":\"4\",\"retry_after_ms\":1500}"));

        StageAudienceListItem[] items = list!.Operations.Single().Items;
        Assert.Multiple(() =>
        {
            Assert.That(list.Count, Is.EqualTo(2));
            Assert.That(list.Operations.Single().Range, Is.EqualTo(new[] { 0, 99 }));
            Assert.That(items[0].UserId, Is.EqualTo(5));
            Assert.That(items[0].IsModerator, Is.True);
            Assert.That(items[0].Nickname, Is.EqualTo("Five"));
            Assert.That(items[0].RequestToSpeakTimestamp, Is.Not.Null);
            Assert.That(items[0].User?.Username, Is.EqualTo("u5"));
            Assert.That(items[1].RequestToSpeakTimestamp, Is.Null);
            Assert.That(items[1].IsModerator, Is.False);
            Assert.That(queued?.RetryAfterMs, Is.EqualTo(1500));
            Assert.That(queued?.ChannelId, Is.EqualTo(4));
        });
    }

    [Test]
    public void LazyRequestSendsTheStageOptions()
    {
        JToken json = JToken.FromObject(new LazyRequestPacket
        {
            Subscriptions = new Dictionary<ulong, GuildSubscription>
            {
                [10] = new GuildSubscription
                {
                    StageWatch = new ulong[] { 4 },
                    StageAudience = new Dictionary<ulong, IEnumerable<int[]>> { [4] = new[] { new[] { 0, 99 } } }
                }
            }
        }, FluxerClient._gatewaySerializer);

        JToken guild = json["subscriptions"]!["10"]!;
        Assert.Multiple(() =>
        {
            Assert.That(guild["stage_watch"]![0]!.Value<string>(), Is.EqualTo("4"));
            Assert.That(guild["stage_audience"]!["4"]![0]!.ToObject<int[]>(), Is.EqualTo(new[] { 0, 99 }));
        });
    }

    [Test]
    public void StageConstantsAreRead()
    {
        Assert.Multiple(() =>
        {
            Assert.That(GuildFeatures.Create(new[] { "STAGE_CHANNELS" }).HasStageChannels, Is.True);
            Assert.That(GuildFeatures.Create(Array.Empty<string>()).HasStageChannels, Is.False);
            Assert.That((int)MessageType.StageStart, Is.EqualTo(27));
            Assert.That((int)MessageType.StageTopic, Is.EqualTo(31));
            Assert.That((ulong)MessageFlag.StageEndedAutomatically, Is.EqualTo(1UL << 24));
            Assert.That((int)ActionType.StageInstanceDeleted, Is.EqualTo(85));
        });
    }
}

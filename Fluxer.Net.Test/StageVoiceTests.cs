using System.Net;
using Fluxer.Net.Voice;

namespace Fluxer.Net.Test;

public class StageVoiceTests
{
    private const string AudienceServer =
        "{\"token\":\"t\",\"endpoint\":\"ws://127.0.0.1:1\",\"connection_id\":\"c1\",\"channel_id\":\"4\",\"guild_id\":\"10\",\"room\":\"guild_10_channel_4_s1\",\"shard\":1}";

    private static (FluxerClient Client, FluxerVoiceClient Voice, RecordingHandler Handler) Create(ChannelType type, HttpStatusCode status = HttpStatusCode.OK)
    {
        RecordingHandler handler = new("{}", status);
        FluxerClient client = new("Bot test", RecordingHandler.Config(new HttpClient(handler)));
        SocketGuild guild = new(client);
        guild.Update(new GuildJson { Id = 10, Name = "Test" });
        client.Gateway.Guilds[10] = guild;
        Channel channel = SocketChannel.Create(client, new ChannelJson { Id = 4, GuildId = 10, Type = type }, guild);
        client.Gateway.Channels[4] = channel;
        guild.Channels[4] = channel;
        client.Gateway.CurrentUser = SocketCurrentUser.Create(client, new UserJson { Id = 1, Username = "bot" });
        FluxerVoiceClient voice = new(client)
        {
            JoinTimeout = TimeSpan.FromMilliseconds(400),
            MoveTimeout = TimeSpan.FromMilliseconds(100)
        };
        return (client, voice, handler);
    }

    private static string Dispatch(string name, string data) => $"{{\"op\":0,\"t\":\"{name}\",\"s\":1,\"d\":{data}}}";

    private static async Task<Exception?> JoinAndFail(FluxerVoiceClient voice)
    {
        try
        {
            await voice.JoinAsync(10, 4);
            return null;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    [Test]
    public async Task JoiningAStageAsksToBecomeASpeaker()
    {
        (FluxerClient client, FluxerVoiceClient voice, RecordingHandler handler) = Create(ChannelType.GuildStageVoice);
        Task<Exception?> join = JoinAndFail(voice);

        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_SERVER_UPDATE", AudienceServer));
        Exception? failure = await join;

        (HttpMethod method, string url, string body) = handler.Requests.Single();
        Assert.Multiple(() =>
        {
            Assert.That(failure, Is.Not.Null.And.Not.InstanceOf<VoiceJoinTimeoutException>());
            Assert.That(method, Is.EqualTo(HttpMethod.Patch));
            Assert.That(url, Does.EndWith("/guilds/10/voice-states/@me"));
            Assert.That(body, Does.Contain("\"channel_id\":\"4\"").And.Contain("\"suppress\":false"));
            Assert.That(voice.GetConnection(10), Is.Null);
        });
    }

    [Test]
    public async Task JoiningAStageStaysInTheAudienceWhenAskedTo()
    {
        (FluxerClient client, FluxerVoiceClient voice, RecordingHandler handler) = Create(ChannelType.GuildStageVoice);
        voice.SpeakOnStages = false;
        Task<Exception?> join = JoinAndFail(voice);

        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_SERVER_UPDATE", AudienceServer));
        await join;

        Assert.That(handler.Requests, Is.Empty);
    }

    [Test]
    public async Task JoiningAVoiceChannelSendsNoStageRequest()
    {
        (FluxerClient client, FluxerVoiceClient voice, RecordingHandler handler) = Create(ChannelType.GuildVoice);
        Task<Exception?> join = JoinAndFail(voice);

        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_SERVER_UPDATE", AudienceServer));
        await join;

        Assert.That(handler.Requests, Is.Empty);
    }

    [Test]
    public async Task ARefusedSpeakerRequestStillConnectsAsAudience()
    {
        (FluxerClient client, FluxerVoiceClient voice, RecordingHandler handler) = Create(ChannelType.GuildStageVoice, HttpStatusCode.Forbidden);
        Task<Exception?> join = JoinAndFail(voice);

        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_SERVER_UPDATE", AudienceServer));
        Exception? failure = await join;

        Assert.Multiple(() =>
        {
            Assert.That(handler.Requests, Has.Count.EqualTo(1));
            Assert.That(failure, Is.Not.Null.And.Not.InstanceOf<Fluxer.Net.Rest.FluxerApiException>());
        });
    }

    [Test]
    public async Task AQueuedJoinWaitsPastTheJoinTimeout()
    {
        (FluxerClient client, FluxerVoiceClient voice, RecordingHandler handler) = Create(ChannelType.GuildStageVoice);
        Task<Exception?> join = JoinAndFail(voice);

        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_JOIN_QUEUED", "{\"guild_id\":\"10\",\"channel_id\":\"4\",\"retry_after_ms\":600}"));
        await Task.Delay(700);
        bool waiting = !join.IsCompleted;
        client.Gateway.GatewayMessageHandler(Dispatch("VOICE_SERVER_UPDATE", AudienceServer));
        Exception? failure = await join;

        Assert.Multiple(() =>
        {
            Assert.That(waiting, Is.True);
            Assert.That(failure, Is.Not.InstanceOf<VoiceJoinTimeoutException>());
            Assert.That(handler.Requests, Has.Count.EqualTo(1));
        });
    }

    [Test]
    public async Task AJoinWithNoAnswerTimesOut()
    {
        (_, FluxerVoiceClient voice, _) = Create(ChannelType.GuildStageVoice);

        Exception? failure = await JoinAndFail(voice);

        Assert.That(failure, Is.InstanceOf<VoiceJoinTimeoutException>());
    }
}

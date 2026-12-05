using System.Net;
using Fluxer.Net.Rest;

namespace Fluxer.Net.Test;

public class ErrorBodyTests
{
    [Test]
    public void AnHtmlErrorPageBecomesAnApiExceptionWithTheStatusCode()
    {
        RecordingHandler handler = new("<html><body>502 Bad Gateway</body></html>", HttpStatusCode.BadGateway);
        FluxerWebhookClient client = new("https://api.fluxer.app/v1/webhooks/12/tok", RecordingHandler.Config(new HttpClient(handler)));

        FluxerApiException? thrown = Assert.ThrowsAsync<FluxerApiException>(() => client.SendMessageAsync("hello"));

        Assert.That(thrown!.HttpCode, Is.EqualTo(HttpStatusCode.BadGateway));
    }

    [Test]
    public void ParseErrorReadsAJsonBodyAndIgnoresAnythingElse()
    {
        Assert.Multiple(() =>
        {
            Assert.That(FluxerBaseApiClient.ParseError("{\"code\":\"UNKNOWN_CHANNEL\",\"message\":\"gone\"}"), Is.Not.Null);
            Assert.That(FluxerBaseApiClient.ParseError("<html></html>"), Is.Null);
            Assert.That(FluxerBaseApiClient.ParseError(""), Is.Null);
        });
    }
}

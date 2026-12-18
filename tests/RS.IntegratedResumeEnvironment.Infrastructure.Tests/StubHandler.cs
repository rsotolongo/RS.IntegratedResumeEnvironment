using System.Net;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Tests;

internal sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
{
    public static StubHandler Json(string body)
    {
        return new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
    }

    public static StubHandler Status(HttpStatusCode code)
    {
        return new StubHandler(_ => new HttpResponseMessage(code));
    }

    public static StubHandler Throwing(Exception exception)
    {
        return new StubHandler(_ => throw exception);
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(respond(request));
    }
}

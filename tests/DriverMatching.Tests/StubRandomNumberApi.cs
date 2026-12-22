using System.Net;

namespace DriverMatching.Tests;

/// <summary>Подменяет внешний API: отвечает без обращения в сеть и запоминает адрес запроса.</summary>
public sealed class StubRandomNumberApi : HttpMessageHandler
{
    private readonly Func<HttpResponseMessage> _respond;

    private StubRandomNumberApi(Func<HttpResponseMessage> respond)
    {
        _respond = respond;
    }

    public Uri? RequestedAddress { get; private set; }

    public static StubRandomNumberApi Returns(string body, HttpStatusCode code = HttpStatusCode.OK)
    {
        return new StubRandomNumberApi(() => new HttpResponseMessage(code) { Content = new StringContent(body) });
    }

    public static StubRandomNumberApi Throws(Exception exception)
    {
        return new StubRandomNumberApi(() => throw exception);
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestedAddress = request.RequestUri;
        return Task.FromResult(_respond());
    }
}

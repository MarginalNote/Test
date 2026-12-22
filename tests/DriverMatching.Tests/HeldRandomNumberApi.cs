using System.Threading.Channels;

namespace DriverMatching.Tests;

/// <summary>«Ворота»: удерживает каждый запрос к внешнему API, пока тест не завершит его сам.</summary>
internal sealed class HeldRandomNumberApi : HttpMessageHandler
{
    private readonly Channel<TaskCompletionSource<HttpResponseMessage>> _held =
        Channel.CreateUnbounded<TaskCompletionSource<HttpResponseMessage>>();

    public Task<TaskCompletionSource<HttpResponseMessage>> WaitForRequestAsync(TimeSpan timeout)
    {
        return _held.Reader.ReadAsync().AsTask().WaitAsync(timeout);
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var gate = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        await _held.Writer.WriteAsync(gate, cancellationToken);

        return await gate.Task;
    }
}

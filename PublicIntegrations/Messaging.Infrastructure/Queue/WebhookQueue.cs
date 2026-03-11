using System.Threading.Channels;

namespace Messaging.Infrastructure.Queue;

public class WebhookQueue<T>
{
    private readonly Channel<T> _queue;

    public WebhookQueue(int capacity = 1000)
    {
        var options = new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait
        };
        _queue = Channel.CreateBounded<T>(options);
    }

    public async ValueTask QueueWebhookAsync(T payload, CancellationToken cancellationToken = default)
    {
        await _queue.Writer.WriteAsync(payload, cancellationToken);
    }

    public IAsyncEnumerable<T> DequeueAsync(CancellationToken cancellationToken = default)
    {
        return _queue.Reader.ReadAllAsync(cancellationToken);
    }
}

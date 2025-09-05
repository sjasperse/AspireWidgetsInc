using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Azure.Storage.Queues;

namespace WidgetsInc.Orders;

public class OrdersSubmittedQueue(
    QueueClient queueClient,
    JsonSerializerOptions jsonSerializerOptions
)
{
    public Task Enqueue(Order order)
    {
        var toBase64 = (string str) => Convert.ToBase64String(Encoding.UTF8.GetBytes(str));

        var traceParentId = Activity.Current!.Id;
        var messageJson = JsonSerializer.Serialize(
            new OrderSubmittedMessage(order.Id, DateTimeOffset.Now, traceParentId),
            jsonSerializerOptions);

        return queueClient.SendMessageAsync(toBase64(messageJson), visibilityTimeout: TimeSpan.FromSeconds(1));
    }
}

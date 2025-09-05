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
        var message = JsonSerializer.Serialize(order, jsonSerializerOptions);

        return queueClient.SendMessageAsync(message, visibilityTimeout: TimeSpan.FromSeconds(1));
    }
}

using Microsoft.Azure.Cosmos;

namespace WidgetsInc.Orders;

public class OrdersRepository(
    CosmosClient cosmosClient
)
{
    private readonly Container orders = cosmosClient.GetContainer("db", "orders");

    public Task UpsertOrder(Order order)
        => orders.UpsertItemAsync(order, new PartitionKey(order.Id));

    public async Task<Order> GetOrder(string id)
    {
        return await orders.ReadItemAsync<Order>(id, new PartitionKey(id));
    }
}

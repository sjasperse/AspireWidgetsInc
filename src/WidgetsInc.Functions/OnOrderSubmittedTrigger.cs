using Microsoft.Azure.Functions.Worker;
using WidgetsInc.Orders;

namespace WidgetsInc.Functions;


public class OnOrderSubmittedTrigger(
    OrdersRepository ordersRepo
)
{
    [Function(nameof(OnOrderSubmittedTrigger))]
    public async Task Run([QueueTrigger("order-submitted")] OrderSubmittedMessage orderSubmitted)
    {
        var order = await ordersRepo.GetOrder(orderSubmitted.OrderId);
        var updatedOrder = order with
        {
            Status = "Received"
        };

        await ordersRepo.UpsertOrder(updatedOrder);
    }
}

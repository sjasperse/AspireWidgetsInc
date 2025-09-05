namespace WidgetsInc.Orders;

public record Order(
    string Id,
    string CustomerId,
    string Status,
    decimal TotalPrice,
    IEnumerable<Order.Item> Items
)
{
    public record Item(
        string ProductId,
        decimal Quantity,
        decimal TotalPrice
    );
}

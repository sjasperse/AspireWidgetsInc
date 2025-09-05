namespace WidgetsInc.Orders;

public record OrderRequest(
    string CustomerId,
    IEnumerable<OrderRequest.Item> Items
)
{
    public record Item(
        string ProductId,
        decimal Quantity
    );
}

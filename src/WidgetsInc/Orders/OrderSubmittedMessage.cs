namespace WidgetsInc.Orders;

public record OrderSubmittedMessage(string OrderId, DateTimeOffset SubmittedAt, string? TraceParentId);

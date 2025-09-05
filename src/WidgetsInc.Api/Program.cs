using Microsoft.AspNetCore.Mvc;
using WidgetsInc;
using WidgetsInc.Orders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.AddServiceDefaults();
builder.AddWidgetsIncCore();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/orders/{orderId}", async (OrdersRepository ordersRepo, string orderId) =>
{
    var order = await ordersRepo.GetOrder(orderId);

    if (order == null) return Results.NotFound("Order not found");

    return Results.Ok(order);
})
    .WithName("OrderGet");

app.MapPost("/api/orders/", async (OrdersSubmittedQueue orderRequestQueue, OrdersRepository ordersRepo, [FromBody]OrderRequest orderRequest) =>
{
    var id = Guid.NewGuid().ToString();

    var orderItems = orderRequest.Items.Select(x => new Order.Item(x.ProductId, x.Quantity, 12.34m));
    var order = new Order(
        Id: id,
        Status: "Submitted",
        CustomerId: orderRequest.CustomerId,
        TotalPrice: orderItems.Sum(x => x.TotalPrice),
        Items: orderItems
    );

    await ordersRepo.UpsertOrder(order);
    await orderRequestQueue.Enqueue(order);

    return Results.Accepted($"/orders/{id}", order);
})
    .WithName("OrderSubmit");

app.Run();

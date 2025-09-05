using Microsoft.AspNetCore.Mvc;
using WidgetsInc;
using WidgetsInc.Orders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddWidgetsIncCore(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/orders/submit", async (OrdersSubmittedQueue orderRequestQueue, OrdersRepository ordersRepo, [FromBody]OrderRequest orderRequest) =>
{
    var id = Guid.NewGuid().ToString();

    var orderItems = orderRequest.Items.Select(x => new Order.Item(x.ProductId, x.Quantity, 12.34m));
    var order = new Order(
        Id: id,
        Status: "Received",
        CustomerId: orderRequest.CustomerId,
        TotalPrice: orderItems.Sum(x => x.TotalPrice),
        Items: orderItems
    );

    await ordersRepo.UpsertOrder(order);
    await orderRequestQueue.Enqueue(order);

    return Results.Accepted($"/orders/{id}", order);
})
    .WithName("SubmitNewOrder");

app.Run();

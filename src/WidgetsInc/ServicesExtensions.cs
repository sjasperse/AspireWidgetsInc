using System.Text.Json;
using Azure.Storage.Queues;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Fluent;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WidgetsInc.Orders;
using Microsoft.Extensions.Hosting;

namespace WidgetsInc;

public static class ServicesExtensions
{
    public static IHostApplicationBuilder AddWidgetsIncCore(this IHostApplicationBuilder builder)
    {
        var defaultJsonOptions = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        builder.AddAzureQueueServiceClient("queues");

        builder.Services.AddSingleton(p =>
        {
            var httpFactory = p.GetRequiredService<IHttpClientFactory>();

            var connStr = builder.Configuration.GetConnectionString("cosmos")!;
            Console.WriteLine(connStr);
            var bldr = new CosmosClientBuilder(connStr);
            bldr.WithHttpClientFactory(() => httpFactory.CreateClient("cosmos"));
            bldr.WithSystemTextJsonSerializerOptions(defaultJsonOptions);

            if (connStr.Contains("AccountEndpoint=http://localhost"))
            {
                bldr.WithConnectionModeGateway();
            }

            return bldr.Build();
        });
        builder.Services.AddSingleton(p =>
            new OrdersSubmittedQueue(
                p.GetRequiredService<QueueServiceClient>().GetQueueClient("order-submitted"),
                defaultJsonOptions
            ));
        builder.Services.AddSingleton(p =>
            new OrdersRepository(
                p.GetRequiredService<CosmosClient>()
            )
        );

        return builder;
    }
}

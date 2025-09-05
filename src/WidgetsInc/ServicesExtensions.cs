using System.Text.Json;
using Azure.Storage.Queues;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Fluent;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WidgetsInc.Orders;

namespace WidgetsInc;

public static class ServicesExtensions
{
    public static IServiceCollection AddWidgetsIncCore(this IServiceCollection services, IConfiguration configuration)
    {
        var defaultJsonOptions = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        services.AddSingleton(p =>
        {
            var httpFactory = p.GetRequiredService<IHttpClientFactory>();

            var connStr = configuration.GetConnectionString("cosmos")!;
            var bldr = new CosmosClientBuilder(connStr);
            bldr.WithHttpClientFactory(() => httpFactory.CreateClient("cosmos"));
            bldr.WithSystemTextJsonSerializerOptions(defaultJsonOptions);

            if (connStr.Contains("AccountEndpoint=http://localhost"))
            {
                bldr.WithConnectionModeGateway();
            }

            return bldr;
        });
        services.AddSingleton(_ =>
            new OrdersSubmittedQueue(
                new QueueClient(new Uri(configuration.GetConnectionString("order-submitted")!)),
                defaultJsonOptions
            ));
        services.AddSingleton(p =>
            new OrdersRepository(
                p.GetRequiredService<CosmosClient>()
            )
        );

        return services;
    }
}

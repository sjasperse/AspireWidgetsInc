#pragma warning disable ASPIRECOSMOSDB001
var builder = DistributedApplication.CreateBuilder(args);

var storage = builder.AddAzureStorage("storage")
    .RunAsEmulator();

var queues = storage.AddQueues("queues");
storage.AddQueue("order-submitted");

var cosmos = builder.AddAzureCosmosDB("cosmos")
    .RunAsPreviewEmulator(e => e.WithDataExplorer(55534))
    .WithHttpEndpoint(8081, 8081);

cosmos.AddCosmosDatabase("db")
    .AddContainer("orders", "/id");

var functions = builder.AddAzureFunctionsProject<Projects.WidgetsInc_Functions>("functions")
    .WithHostStorage(storage)
    .WithReference(queues)
    .WithReference(cosmos)
    .WithEnvironment("ConnectionStrings__cosmos", cosmos)
    .WithExternalHttpEndpoints()
    .WithEnvironment(c =>
    {
        // ugly, but removes noise from the worker polling for queue messages
        c.EnvironmentVariables.Remove("AzureFunctionsJobHost__telemetryMode");
    });

var api = builder.AddProject<Projects.WidgetsInc_Api>("api")
    .WithReference(queues)
    .WithReference(cosmos);

builder.AddNpmApp("website", "../WidgetsInc.Website")
    .WithEnvironment("API_BASE_URL", api.GetEndpoint("https"))
    .WaitFor(api)
    .WithHttpEndpoint(56598, env: "HTTP_PORT");


builder.Build().Run();

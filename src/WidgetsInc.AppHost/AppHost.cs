#pragma warning disable ASPIRECOSMOSDB001
var builder = DistributedApplication.CreateBuilder(args);

var storage = builder.AddAzureStorage("storage")
    .RunAsEmulator();

var orderRequestsQueue = storage.AddQueue("order-submitted");

var cosmos = builder.AddAzureCosmosDB("cosmos")
    .RunAsPreviewEmulator(e => e.WithDataExplorer());

cosmos.AddCosmosDatabase("db")
    .AddContainer("orders", "/id");

var functions = builder.AddAzureFunctionsProject<Projects.WidgetsInc_Functions>("functions")
    // .WithHostStorage(storage)
    // .WithReference(cosmos)
    // .WithExternalHttpEndpoints()
    ;

var api = builder.AddProject<Projects.WidgetsInc_Api>("api")
    .WithReference(orderRequestsQueue)
    .WithReference(cosmos);

builder.Build().Run();

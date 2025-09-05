using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;
using WidgetsInc;
using WidgetsInc.Functions;

var builder = FunctionsApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddWidgetsIncCore();

builder.ConfigureFunctionsWebApplication()
    .UseMiddleware<TracingMiddleware>();

builder.Build().Run();

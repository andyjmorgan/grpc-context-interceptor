using GrpcClient;
using GrpcCommon.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// Register gRPC client and identity service using extension methods
builder.Services.AddGreeterClient("http://localhost:5057");
builder.Services.AddIdentityService();

// Register application service
builder.Services.AddHostedService<ClientApp>();

var host = builder.Build();
await host.RunAsync();

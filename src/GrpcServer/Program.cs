using GrpcServer.Interceptors;
using GrpcServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Register identity service as scoped
builder.Services.AddScoped<IServerIdentityService, ServerIdentityService>();

// Add services to the container.
builder.Services.AddGrpc(options =>
{
    options.Interceptors.Add<ServerIdentityInterceptor>();
    options.Interceptors.Add<LoggingInterceptor>();
});

// Register the interceptors
builder.Services.AddScoped<ServerIdentityInterceptor>();
builder.Services.AddSingleton<LoggingInterceptor>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GreeterService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();

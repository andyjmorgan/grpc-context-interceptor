using GrpcCommon.Services;
using GrpcServer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GrpcClient;

public class ClientApp : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostApplicationLifetime _lifetime;
    private readonly ILogger<ClientApp> _logger;

    public ClientApp(
        IServiceProvider serviceProvider,
        IHostApplicationLifetime lifetime,
        ILogger<ClientApp> logger)
    {
        _serviceProvider = serviceProvider;
        _lifetime = lifetime;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _lifetime.ApplicationStarted.Register(() =>
        {
            Task.Run(async () =>
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var scopedServices = scope.ServiceProvider;
                    var client = scopedServices.GetRequiredService<Greeter.GreeterClient>();
                    var identityService = scopedServices.GetRequiredService<IIdentityService>();
                    var identity = await identityService.GetIdentityAsync();
                    _logger.LogInformation("Identity: UserId={UserId}, UserName={UserName}, TenantId={TenantId}",
                        identity.UserId, identity.UserName, identity.TenantId);
                    var reply = await client.SayHelloAsync(new HelloRequest { Name = "name" }, cancellationToken: cancellationToken);
                    _logger.LogInformation("Response from server: {Message}", reply.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error calling gRPC service");
                }
                finally
                {
                    _lifetime.StopApplication();
                }
            }, cancellationToken);
        });

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

using Grpc.Core;
using GrpcServer;

namespace GrpcServer.Services;

public class GreeterService : Greeter.GreeterBase
{
    private readonly ILogger<GreeterService> _logger;
    private readonly IServerIdentityService _identityService;

    public GreeterService(ILogger<GreeterService> logger, IServerIdentityService identityService)
    {
        _logger = logger;
        _identityService = identityService;
    }

    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        var identity = _identityService.GetIdentity();

        var message = $"Hello {request.Name}! " +
                      $"You are authenticated as User: {identity.UserName} (ID: {identity.UserId}), " +
                      $"Tenant: {identity.TenantId}";

        if (identity.ProjectId.HasValue)
        {
            message += $", Project: {identity.ProjectId.Value}";
        }

        _logger.LogInformation("Greeting user {UserName} from tenant {TenantId}",
            identity.UserName, identity.TenantId);

        return Task.FromResult(new HelloReply
        {
            Message = message
        });
    }
}

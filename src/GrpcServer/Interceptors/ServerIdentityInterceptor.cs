using Grpc.Core;
using Grpc.Core.Interceptors;
using GrpcCommon.Models;
using GrpcServer.Services;

namespace GrpcServer.Interceptors;

public class ServerIdentityInterceptor : Interceptor
{
    private readonly ILogger<ServerIdentityInterceptor> _logger;

    public ServerIdentityInterceptor(ILogger<ServerIdentityInterceptor> logger)
    {
        _logger = logger;
    }

    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        // Get the identity service from the HTTP context
        var httpContext = context.GetHttpContext();
        var identityService = httpContext.RequestServices.GetService<IServerIdentityService>();

        if (identityService != null)
        {
            // Extract identity information from headers
            var headers = context.RequestHeaders;
            var userIdHeader = headers.GetValue("x-user-id");
            var userNameHeader = headers.GetValue("x-user-name");
            var tenantIdHeader = headers.GetValue("x-tenant-id");
            var projectIdHeader = headers.GetValue("x-project-id");

            var identity = new IdentityModel
            {
                UserId = Guid.TryParse(userIdHeader, out var userId) ? userId : Guid.Empty,
                UserName = userNameHeader ?? "Unknown",
                TenantId = Guid.TryParse(tenantIdHeader, out var tenantId) ? tenantId : Guid.Empty,
                ProjectId = Guid.TryParse(projectIdHeader, out var projectId) ? projectId : null
            };

            // Set the identity in the scoped service
            identityService.CurrentIdentity = identity;

            _logger.LogInformation("Identity populated from headers: UserId={UserId}, UserName={UserName}, TenantId={TenantId}, ProjectId={ProjectId}",
                identity.UserId, identity.UserName, identity.TenantId, identity.ProjectId);
        }

        // Continue with the request
        return await continuation(request, context);
    }
}

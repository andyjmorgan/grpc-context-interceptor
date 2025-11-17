using Grpc.Core;
using Grpc.Core.Interceptors;

namespace GrpcServer.Interceptors;

public class LoggingInterceptor : Interceptor
{
    private readonly ILogger<LoggingInterceptor> _logger;

    public LoggingInterceptor(ILogger<LoggingInterceptor> logger)
    {
        _logger = logger;
    }

    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        // Log incoming headers
        var headers = context.RequestHeaders;
        var userId = headers.GetValue("x-user-id");
        var userName = headers.GetValue("x-user-name");
        var tenantId = headers.GetValue("x-tenant-id");
        var projectId = headers.GetValue("x-project-id");

        _logger.LogInformation("Received request from UserId={UserId}, UserName={UserName}, TenantId={TenantId}, ProjectId={ProjectId}",
            userId, userName, tenantId, projectId);

        // Continue with the request
        return await continuation(request, context);
    }
}

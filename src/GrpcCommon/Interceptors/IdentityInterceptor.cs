using Grpc.Core;
using Grpc.Core.Interceptors;
using GrpcCommon.Services;
using Microsoft.Extensions.Logging;

namespace GrpcCommon.Interceptors;

public class IdentityInterceptor : Interceptor
{
    private readonly IIdentityService _identityService;
    private readonly ILogger<IdentityInterceptor> _logger;

    public IdentityInterceptor(IIdentityService identityService, ILogger<IdentityInterceptor> logger)
    {
        _identityService = identityService;
        _logger = logger;
    }

    public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation)
    {
        // Get identity and add headers synchronously
        var identity = _identityService.GetIdentityAsync().GetAwaiter().GetResult();

        var headers = context.Options.Headers ?? new Metadata();

        // Add identity information to headers
        headers.Add("x-user-id", identity.UserId.ToString());
        headers.Add("x-user-name", identity.UserName);
        headers.Add("x-tenant-id", identity.TenantId.ToString());

        if (identity.ProjectId.HasValue)
        {
            headers.Add("x-project-id", identity.ProjectId.Value.ToString());
        }

        _logger.LogDebug("Adding identity headers: UserId={UserId}, UserName={UserName}, TenantId={TenantId}, ProjectId={ProjectId}",
            identity.UserId, identity.UserName, identity.TenantId, identity.ProjectId);

        var newOptions = context.Options.WithHeaders(headers);
        var newContext = new ClientInterceptorContext<TRequest, TResponse>(
            context.Method,
            context.Host,
            newOptions);

        return continuation(request, newContext);
    }
}

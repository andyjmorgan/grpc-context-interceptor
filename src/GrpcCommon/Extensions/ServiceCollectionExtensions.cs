using GrpcCommon.Interceptors;
using GrpcCommon.Services;
using GrpcServer;
using Microsoft.Extensions.DependencyInjection;

namespace GrpcCommon.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the IIdentityService to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to add the identity service to.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddIdentityService(this IServiceCollection services)
    {
        services.AddScoped<IIdentityService, IdentityService>();
        return services;
    }

    /// <summary>
    /// Adds the gRPC Greeter client to the dependency injection container with identity interceptor.
    /// </summary>
    /// <param name="services">The service collection to add the gRPC client to.</param>
    /// <param name="serverAddress">The address of the gRPC server.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddGreeterClient(this IServiceCollection services, string serverAddress)
    {
        // Register the identity interceptor
        services.AddScoped<IdentityInterceptor>();

        // Register the gRPC client with interceptor
        services.AddGrpcClient<Greeter.GreeterClient>(options =>
        {
            options.Address = new Uri(serverAddress);
        })
        .AddInterceptor<IdentityInterceptor>();

        return services;
    }
}
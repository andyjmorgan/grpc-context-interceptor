# gRPC Context Interceptor

A .NET 9 demonstration project showing how to use gRPC interceptors to propagate identity context information between client and server applications.

## Overview

This project demonstrates a practical pattern for passing user identity and tenant information through gRPC headers using custom interceptors. The solution includes:

- **GrpcServer**: A gRPC server that extracts identity information from request headers
- **GrpcClient**: A client application that automatically injects identity information into outgoing requests
- **GrpcCommon**: Shared models, interceptors, and service definitions

## Key Features

- **Automatic Identity Propagation**: Client-side interceptor automatically adds identity headers to all gRPC calls
- **Server-Side Identity Extraction**: Server-side interceptor extracts identity information and makes it available via scoped services
- **Dependency Injection Integration**: Fully integrated with .NET's DI container for clean service registration
- **Logging Support**: Built-in logging interceptor for debugging and monitoring

## Project Structure

```
grpcinterceptortest/
├── src/
│   ├── GrpcServer/          # Server application
│   │   ├── Interceptors/    # Server-side interceptors
│   │   └── Services/        # gRPC service implementations
│   ├── GrpcClient/          # Client application
│   └── GrpcCommon/          # Shared code
│       ├── Interceptors/    # Client-side interceptors
│       ├── Models/          # Shared models
│       ├── Services/        # Service interfaces
│       └── Protos/          # Protocol buffer definitions
└── GrpcInterceptorTest.sln
```

## Architecture

### Client Side

The `IdentityInterceptor` (GrpcCommon) automatically adds identity information to all outgoing gRPC requests:

```csharp
public class IdentityInterceptor : Interceptor
{
    public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(...)
    {
        var identity = _identityService.GetIdentityAsync().GetAwaiter().GetResult();
        var headers = context.Options.Headers ?? new Metadata();

        // Add identity headers
        headers.Add("x-user-id", identity.UserId.ToString());
        headers.Add("x-user-name", identity.UserName);
        headers.Add("x-tenant-id", identity.TenantId.ToString());
        // ...
    }
}
```

### Server Side

The `ServerIdentityInterceptor` extracts identity information from headers and populates a scoped service:

```csharp
public class ServerIdentityInterceptor : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(...)
    {
        var identityService = httpContext.RequestServices.GetService<IServerIdentityService>();

        // Extract identity from headers
        var identity = new IdentityModel
        {
            UserId = Guid.Parse(headers.GetValue("x-user-id")),
            UserName = headers.GetValue("x-user-name"),
            TenantId = Guid.Parse(headers.GetValue("x-tenant-id")),
            ProjectId = Guid.Parse(headers.GetValue("x-project-id"))
        };

        identityService.CurrentIdentity = identity;
        // ...
    }
}
```

## Getting Started

### Prerequisites

- .NET 9 SDK
- IDE (Visual Studio 2022, Rider, or VS Code)

### Running the Application

1. Clone the repository:
   ```bash
   git clone git@github.com:andyjmorgan/grpc-context-interceptor.git
   cd grpc-context-interceptor
   ```

2. Start the server:
   ```bash
   cd src/GrpcServer
   dotnet run
   ```
   The server will start on `http://localhost:5057`

3. In a separate terminal, run the client:
   ```bash
   cd src/GrpcClient
   dotnet run
   ```

### Expected Output

**Server Console:**
```
Identity populated from headers: UserId=123e4567-e89b-12d3-a456-426614174000,
UserName=TestUser, TenantId=123e4567-e89b-12d3-a456-426614174001,
ProjectId=123e4567-e89b-12d3-a456-426614174002
```

**Client Console:**
```
Adding identity headers: UserId=123e4567-e89b-12d3-a456-426614174000,
UserName=TestUser, TenantId=123e4567-e89b-12d3-a456-426614174001
Greeting: Hello TestUser from server with identity context
```

## Identity Model

The `IdentityModel` class defines the structure of the identity information:

```csharp
public class IdentityModel
{
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public Guid TenantId { get; set; }
    public Guid? ProjectId { get; set; }
}
```

## Service Registration

### Client Configuration

```csharp
builder.Services.AddGreeterClient("http://localhost:5057");
builder.Services.AddIdentityService();
```

### Server Configuration

```csharp
builder.Services.AddScoped<IServerIdentityService, ServerIdentityService>();
builder.Services.AddGrpc(options =>
{
    options.Interceptors.Add<ServerIdentityInterceptor>();
    options.Interceptors.Add<LoggingInterceptor>();
});
```

## Use Cases

This pattern is useful for:

- **Multi-tenant applications**: Automatically propagate tenant context
- **User identity tracking**: Track user actions across service boundaries
- **Authorization and audit logging**: Maintain user context for security and compliance
- **Microservices architecture**: Pass context between services without explicit parameters

## Technologies

- .NET 9
- gRPC
- Protocol Buffers
- Grpc.Core
- Microsoft.Extensions.DependencyInjection

## License

MIT

## Author

Andrew Morgan

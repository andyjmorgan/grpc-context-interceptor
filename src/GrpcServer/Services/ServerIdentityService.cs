using GrpcCommon.Models;

namespace GrpcServer.Services;

public interface IServerIdentityService
{
    IdentityModel? CurrentIdentity { get; set; }
    IdentityModel GetIdentity();
}

public class ServerIdentityService : IServerIdentityService
{
    public IdentityModel? CurrentIdentity { get; set; }

    public IdentityModel GetIdentity()
    {
        return CurrentIdentity ?? new IdentityModel
        {
            UserId = Guid.Empty,
            UserName = "Unknown",
            TenantId = Guid.Empty,
            ProjectId = null
        };
    }
}

namespace GrpcCommon.Services;

using GrpcCommon.Models;

public class IdentityService : IIdentityService
{
    public Task<IdentityModel> GetIdentityAsync()
    {
        return Task.FromResult(new IdentityModel
        {
            ProjectId = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            UserName = "Andy"
        });
    }
}
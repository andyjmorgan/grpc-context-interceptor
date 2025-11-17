namespace GrpcCommon.Services;

using GrpcCommon.Models;

public interface IIdentityService
{
    public Task<IdentityModel> GetIdentityAsync();
}
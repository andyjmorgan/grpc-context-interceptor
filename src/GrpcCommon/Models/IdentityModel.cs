namespace GrpcCommon.Models;

public class IdentityModel
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public Guid? ProjectId { get; set; }
}
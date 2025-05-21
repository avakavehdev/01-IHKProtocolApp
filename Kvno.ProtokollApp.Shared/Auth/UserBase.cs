namespace Kvno.ProtokollApp.Shared.Auth;

public record UserBase
{
    public string NameClaimType { get; set; } = ClaimTypes.Name;

    public string RoleClaimType { get; set; } = ClaimTypes.Role;

    public ICollection<ClaimValue> Claims { get; set; } = new List<ClaimValue>();
}

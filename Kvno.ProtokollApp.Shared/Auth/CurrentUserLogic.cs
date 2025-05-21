namespace Kvno.ProtokollApp.Shared.Auth;

public class CurrentUserLogic(ClaimsPrincipal principal) : ICurrentUserLogic
{
    public User GetCurrentUser()
    {
        var user = new User();

        if(!principal?.Identity?.IsAuthenticated ?? true)
        {
            return user;
        }

        var claims = principal!.FindAll(ClaimTypes.Role);

        user.IsAuthenticated = true;

        var upn = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Upn)?.Value ?? string.Empty;

        user.UserName = GetUserName(upn);
        user.FirstName = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value ?? string.Empty;
        user.LastName = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Surname)?.Value ?? string.Empty;
        user.Email = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value ?? string.Empty;
        user.UserRoles = GetUserRoles(claims).ToArray();

        if(principal.Identity is ClaimsIdentity claimsIdentity)
        {
            user.NameClaimType = claimsIdentity.NameClaimType;
            user.RoleClaimType = claimsIdentity.RoleClaimType;

            if(principal?.Claims.Any() ?? false)
            {
                user.Claims = principal.Claims.Select(x => new ClaimValue(x.Type, x.Value)).ToList();
            }
        }

        return user;
    }

    private static string GetUserName(string upn) => upn[..upn.IndexOf('@')];

    private static IEnumerable<UserRole> GetUserRoles(IEnumerable<Claim> claims)
        => Enum.GetNames<UserRole>().Where(x => claims.Select(y => y.Value).Contains(x))
                                    .Select(Enum.Parse<UserRole>);
}

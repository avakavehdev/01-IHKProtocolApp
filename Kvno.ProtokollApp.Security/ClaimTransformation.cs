namespace Kvno.ProtokollApp.Security;

public class ClaimTransformation : IClaimsTransformation
{
    private readonly ILogger<ClaimTransformation> _logger;
    private readonly IConfiguration _configuration;

    public ClaimTransformation(ILogger<ClaimTransformation> logger, IConfiguration config)
        => (_logger, _configuration) = (logger, config);

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal claimsPrincipal)
        => await TransformRolesAsync(claimsPrincipal);

    public Task<ClaimsPrincipal> TransformRolesAsync(ClaimsPrincipal claimsPrincipal)
    {
        if(!claimsPrincipal.HasClaim(claim => claim.Type == ClaimTypes.Role))
        {
            return Task.FromResult(claimsPrincipal);
        }

        var transformedPrincipal = new ClaimsPrincipal();

        var roleClaims = claimsPrincipal.FindAll(ClaimTypes.Role).ToList();

        _logger.LogDebug("All roleClaims of User {User}: {roleClaims}",
            claimsPrincipal.Identity!.Name,
            roleClaims.Select(x => x.Value).ToList());

        var resultClaims = new List<Claim>();
        foreach(var accessSection in _configuration.GetSection("AccessControl").GetChildren())
        {
            var adGroups = accessSection.Get<string>()!.Split(",").Select(x => x.Trim()).ToArray();
            _logger.LogDebug("Found following ADGroups for Access {accessSection} in config file: {@adGroups}",
                accessSection.Key,
                adGroups);

            var relevantClaims = adGroups.Where(x => roleClaims.Select(r => r.Value).Contains(x));
            _logger.LogDebug("Found follwing matching claims: {@relevantClaims}",
                relevantClaims);

            resultClaims.AddRange(relevantClaims.Select(x => new Claim(ClaimTypes.Role, accessSection.Key)));

            if(adGroups.Contains("*") || adGroups?.Length == 0)
            {
                resultClaims.Add(new Claim(ClaimTypes.Role, accessSection.Key));
            }
        }

        resultClaims = claimsPrincipal.Claims.Except(roleClaims)
                                             .Concat(resultClaims)
                                             .ToList();

        var identity = new ClaimsIdentity(resultClaims, claimsPrincipal.Identity.AuthenticationType);
        transformedPrincipal.AddIdentity(identity);

        return Task.FromResult(transformedPrincipal);
    }
}

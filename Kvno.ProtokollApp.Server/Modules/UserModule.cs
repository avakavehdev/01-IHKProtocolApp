namespace Kvno.ProtokollApp.Server.Modules;

public class UserModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(ApiAuthDefaults.UserPath);

        group.MapGet("/", GetCurrentUser)
             .AllowAnonymous();

        group.MapGet(ApiAuthDefaults.LogIn, Login)
             .AllowAnonymous();

        group.MapPost(ApiAuthDefaults.LogOut, LogOut)
             .ValidateAntiforgery()
             .RequireAuthorization(PolicyDefaults.ReadAccess);

        group.MapGet(ApiAuthDefaults.LogOut, LogOut)
             .RequireAuthorization(PolicyDefaults.ReadAccess);
    }

    public IResult GetCurrentUser(ICurrentUserLogic currentUserLogic)
    {
        var user = currentUserLogic.GetCurrentUser();
        return Results.Ok(user);
    }

    public IResult Login(string? returnUrl = null) => Results.Challenge(new AuthenticationProperties
    {
        RedirectUri = !string.IsNullOrEmpty(returnUrl) ? returnUrl : "/",
    });

    public IResult LogOut() => Results.SignOut(new AuthenticationProperties
    {
        RedirectUri = "/"
    },
    new string[]
    {
        CookieAuthenticationDefaults.AuthenticationScheme,
        OpenIdConnectDefaults.AuthenticationScheme
    });
}

namespace Kvno.ProtokollApp.Server.Modules;

public class VersionModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("api/version", () => Assembly.GetExecutingAssembly().GetName().Version)
           .AllowAnonymous();
    }
}

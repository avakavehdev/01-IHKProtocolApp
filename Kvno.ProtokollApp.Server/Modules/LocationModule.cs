
namespace Kvno.ProtokollApp.Server.Modules;

public class LocationModule : ICarterModule
{

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/Location");

        group.MapGet("/list", GetAllLocations)
             .AllowAnonymous();
    }

    public IResult GetAllLocations(ILocationLogic locationLogic)
    {
        var locations = locationLogic.GetAllLocations();
        return Results.Ok(locations);
    }






}

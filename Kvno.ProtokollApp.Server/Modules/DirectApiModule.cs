namespace Kvno.ProtokollApp.Server.Modules;

public class DirectApiModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/Direct");

        group.MapGet("/", Get)
             .AllowAnonymous();

        group.MapGet("test", Test)
             .AllowAnonymous();

        //group.MapPost("/", TestPost)
        //     .ValidateAntiforgery()
        //     .RequireAuthorization(PolicyDefaults.ReadAccess);

        group.MapPost("AdminAction", () => Results.Ok())
             .ValidateAntiforgery()
             .RequireAuthorization(PolicyDefaults.AdminAccess);
    }

    public IResult Get()
        => Results.Ok(new List<string> { "some data", "more data", "loads of data" });

    public IResult Test([FromBody] Direct test)
    {
        test.Text = test.Text == "test" ? "teststatus: OK" : "teststatus: FAILED";
        return Results.Ok(test);
    }

    //public IResult TestPost([FromBody] Direct test)
    //{
    //    test.Text = directLogic.GetDirectResult();

    //    return Results.Ok(test);
    //}
}

namespace Kvno.ProtokollApp.Server.Modules;

public class ParticipantModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/Participant");
        group.MapGet("/list", GetParticipants);
    }
    public  IResult GetParticipants(IParticipantLogic _participantLogic)
    {
        IEnumerable<Participant> participants =  _participantLogic.GetParticipants();
        if(participants == null)
        {
            return Results.Problem();
        }
        else
        {
            return Results.Ok(participants);
        }
    }
}

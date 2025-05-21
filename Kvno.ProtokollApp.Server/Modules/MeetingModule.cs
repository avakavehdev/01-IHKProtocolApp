
namespace Kvno.ProtokollApp.Server.Modules;

public class MeetingModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/Meeting");
        group.MapGet("/list", GetMeetings)
               .AllowAnonymous();
        group.MapGet("/find", Find)
               .AllowAnonymous();
        group.MapPut("/edit", Edit)      //Post chon mikhaim  meeting'ha ro sabt knim.   [Get:gereftan, Post:sabt, Put:edit, delete:hazf]
        .AllowAnonymous();
        group.MapPost("/add", AddMeeting)   
         .AllowAnonymous();
        group.MapDelete("/delete", Delete)      //Post chon mikhaim  meeting'ha ro sabt knim.   [Get:gereftan, Post:sabt, Put:edit, delete:hazf]
.AllowAnonymous();
    }
    public async Task<IResult> Delete([FromQuery] Guid id, IMeetingLogic meetingLogic)
    {
        bool r = await meetingLogic.DeleteMeeting(id);
        if(r == true)
            return Results.Ok();
        else
            return Results.Problem();
    }
    public async Task<IResult> Edit([FromBody] Meeting meeting, IMeetingLogic meetingLogic)
    {
        bool r = await meetingLogic.EditMeetingAsync(meeting);
        if(r == true)
            return Results.Ok();
        else
            return Results.Problem();
    }

    public async Task<IResult> GetMeetings(IMeetingLogic _meetingLogic)
    {
        IEnumerable<Meeting> meetings = await _meetingLogic.GetMeetings();
        if(meetings == null)
        {
            return Results.Problem();
        }
        else
        {
            return Results.Ok(meetings);
        }
    }
    public async Task<IResult> Find([FromQuery] Guid id, IMeetingLogic meetingLogic)
    {
        Meeting? data = await meetingLogic.FindMeeting(id);
        return Results.Ok(data);
    }
    public async Task<IResult> AddMeeting([FromBody]Meeting meeting, IMeetingLogic _meetingLogic)
    {
        bool result = await _meetingLogic.AddMeeting(meeting);
        if(result == true)
            return Results.Ok();
        else 
            return Results.Problem();
    }
}

namespace Kvno.ProtokollApp.Server.Middlewares;

public class AccessLogMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext httpContext, RequestDelegate next)
    {
        var user = httpContext.User;
        var upn = user?.FindFirst(ClaimTypes.Upn)?.Value ?? "No user";

        using(Serilog.Context.LogContext.PushProperty("UserUpn", upn))
        {
            await next(httpContext);
        }
    }
}

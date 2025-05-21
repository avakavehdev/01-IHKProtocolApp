namespace Kvno.ProtokollApp.Server.Middlewares;

public class ExceptionMiddleware(ILoggerFactory loggerFactory) : IMiddleware
{
    public async Task InvokeAsync(HttpContext httpContext, RequestDelegate next)
    {
        var loggerContext = httpContext?.GetEndpoint()?.DisplayName ?? "ProtokollApp";
        var logger = loggerFactory.CreateLogger(loggerContext);

        try
        {
            await next(httpContext!);
        }
        catch(Exception e)
        {
            logger.LogError(e, "Something went wrong!");
            httpContext!.Response.StatusCode = StatusCodes.Status500InternalServerError;
        }
    }
}

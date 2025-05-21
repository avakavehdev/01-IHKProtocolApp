namespace Kvno.ProtokollApp.Server.Middlewares;

public class KvnoLogLevelEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var kvnoLogLevel = logEvent.Level switch
        {
            LogEventLevel.Debug => "DEBUG",
            LogEventLevel.Error => "ERROR",
            LogEventLevel.Fatal => "FATAL",
            LogEventLevel.Information => "INFO",
            LogEventLevel.Warning => "WARN",
            LogEventLevel.Verbose or _ => "ALL",
        };

        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("KvnoLogLevel", kvnoLogLevel));
    }
}

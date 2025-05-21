namespace Kvno.ProtokollApp.Server.Middlewares;

public class LogCategoryEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var category = "Technical";
        var eventId = logEvent.Properties.FirstOrDefault(x => x.Key == "EventId").Value;

        if(eventId != null && eventId.ToString().Contains($"Id: {LogCategory.Fachlich}"))
        {
            category = "Fachlich";
        }

        logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("LogCategory", category));
    }
}

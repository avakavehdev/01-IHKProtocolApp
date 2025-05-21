namespace Kvno.ProtokollApp.Server.Filters;

public class ValidationFilter<T>(IValidator<T> validator, ILogger<IValidator<T>> logger) : IEndpointFilter
    where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var toValidateSingle = context.Arguments.OfType<T>() ?? Array.Empty<T>();
        var toValidateList = context.Arguments.OfType<IEnumerable<T>>().SelectMany(x => x.Select(y => y)) ?? Array.Empty<T>();
        var toValidate = toValidateSingle.Concat(toValidateList);

        var all = await Task.WhenAll(toValidate.Select(async x => await validator.ValidateAsync(x)));

        var errors = all.SelectMany(a => a.Errors).ToList();
        foreach(var e in errors)
        {
            logger.LogWarning("Validator triggered for: {er}", e.ErrorMessage);
        }

        return all.Any(a => !a.IsValid) ? Results.BadRequest() : await next(context);
    }
}

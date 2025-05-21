//var builder = WebAssemblyHostBuilder.CreateDefault(args);

//Log.Logger = new LoggerConfiguration()
//                .WriteTo.BrowserConsole()
//                .CreateLogger();
//try
//{

//    builder.Logging.ClearProviders();

//    if(builder.HostEnvironment.IsDevelopment())
//    {
//        builder.Logging.AddSerilog(Log.Logger);
//    }

//    var services = builder.Services;

//    services.AddOptions();
//    //services.AddAuthorizationCore(AuthorizationHelper.AddAuthorization);

//    //services.TryAddSingleton<AuthenticationStateProvider, KvnoAuthenticationStateProvider>();
//    //services.TryAddSingleton(sp => (KvnoAuthenticationStateProvider)sp.GetRequiredService<AuthenticationStateProvider>());
//    //services.AddTransient<AuthorizedHandler>();
//    //services.AddSingleton<IKvnoAuthenticationStateProvider, KvnoAuthenticationStateProvider>(sp => (KvnoAuthenticationStateProvider)sp.GetRequiredService<AuthenticationStateProvider>());

//    builder.RootComponents.Add<App>("#app");

//    services.AddHttpClient("default", client =>
//    {
//        client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
//        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
//    });

//    //services.AddHttpClient("authorizedClient", client =>
//    //{
//    //    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
//    //    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
//    //}).AddHttpMessageHandler<AuthorizedHandler>();

//    //services.AddTransient(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("default"));

//    //services.AddTransient<IAuthorizedAntiForgeryClientFactory, AuthorizedAntiForgeryClientFactory>()
//    //        .AddScoped<ICurrentUserLogic, CurrentUserLogic>()
//    //        .AddScoped(sp => sp.GetRequiredService<AuthenticationStateProvider>().GetAuthenticationStateAsync().Result.User);

//    services.AddMudServices(config =>
//    {
//        config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomLeft;

//        config.SnackbarConfiguration.PreventDuplicates = false;
//        config.SnackbarConfiguration.NewestOnTop = false;
//        config.SnackbarConfiguration.ShowCloseIcon = true;
//        config.SnackbarConfiguration.VisibleStateDuration = 5000;
//        config.SnackbarConfiguration.HideTransitionDuration = 500;
//        config.SnackbarConfiguration.ShowTransitionDuration = 500;
//        config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
//        config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
//    });

//    services.AddBlazoredSessionStorage();

//    //services.AddValidatorsFromAssemblyContaining<TerminValidator>();

//    await builder.Build().RunAsync();
//}
//catch(Exception e)
//{
//    Log.Logger.Fatal(e, "WebApplication initialization failed!");
//}
//finally
//{
//    Log.CloseAndFlush();
//}

using System.Reflection.Metadata;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

builder.Services.AddMudServices(config =>
    {
        config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomLeft;

        config.SnackbarConfiguration.PreventDuplicates = false;
        config.SnackbarConfiguration.NewestOnTop = false;
        config.SnackbarConfiguration.ShowCloseIcon = true;
        config.SnackbarConfiguration.VisibleStateDuration = 5000;
        config.SnackbarConfiguration.HideTransitionDuration = 500;
        config.SnackbarConfiguration.ShowTransitionDuration = 500;
        config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
        config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
    });
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddHttpClient("default", client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});
await builder.Build().RunAsync();

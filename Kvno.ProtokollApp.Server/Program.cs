var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;
var env = builder.Environment;

Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .Enrich.With(new LogCategoryEnricher(), new KvnoLogLevelEnricher())
                .CreateLogger();

try
{
    services.AddLogging(l => l.ClearProviders().AddSerilog(Log.Logger));

    string connectionString = configuration.GetConnectionString("ProtokollApp");

    builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

    services.AddAntiforgery(options =>
    {
        options.HeaderName = AntiforgeryDefaults.Headername;
        options.Cookie.Name = AntiforgeryDefaults.Cookiename;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });

    var thmbprnt = configuration["WebSiteHttpsCertificateThumbprint"];
    services.AddDataProtection()
            .PersistKeysToDbContext<Context>()
            .SetApplicationName(AppDefaults.AppId);
    //.ProtectKeysWithCertificate(thmbprnt!);

    services.AddDistributedSqlServerCache(options =>
    {
        options.ConnectionString = connectionString;
        options.SchemaName = "dbo";
        options.TableName = "Cache";
    });

    services.AddHttpClient()
            .AddOptions();

    services.AddScoped(sp => sp.GetRequiredService<IHttpContextAccessor>().HttpContext?.User ?? new ClaimsPrincipal());

    //services.AddSingleton<ITicketStore, KvnoTicketStore>()
    //        .AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
    //        .Configure<ITicketStore>((options, store) => options.SessionStore = store);

    services.AddDbContext<Context>((options) =>
    {
        options.UseSqlServer(connectionString, o =>
        {
            o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            o.MigrationsAssembly("Kvno.ProtokollApp.DL.Database");
            o.EnableRetryOnFailure();
        });

        if(env.IsDevelopment())
        {
            options.EnableSensitiveDataLogging()
                   .EnableDetailedErrors();
        }
    });

    //services.AddAuthentication(options =>
    //{
    //    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    //    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    //})
    //.AddCookie()
    //.AddOpenIdConnect(options => configuration.Bind("Oidc", options));

    services.AddTransient<IClaimsTransformation, ClaimTransformation>()
            .AddScoped<ICurrentUserLogic, CurrentUserLogic>();

    //services.AddAuthorization(AuthorizationHelper.AddAuthorization);

    services.AddCarter();

    services.AddHttpContextAccessor()
            .AddScoped<ExceptionMiddleware>()
            .AddScoped<AccessLogMiddleware>()
            .AddScoped<ILocationLogic, LocationLogic>()
            .AddScoped<IParticipantLogic, ParticipantLogic>()
            .AddScoped<IMeetingLogic, MeetingLogic>()
            .AddRazorPages();

    services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        //options.SerializerOptions.AddContext<AppJsonSerializerContext>(); // <-- massive performance boost in dotnet 8
    });

    var app = builder.Build();

    if(app.Environment.IsDevelopment())
    {
        app.UseWebAssemblyDebugging();
    }
    else
    {
        app.UseHsts();
    }

    //app.UseSecurityHeaders(SecurityHeadersDefinitions.GetHeaderPolicyCollection(app.Environment.IsDevelopment(),
    //                    configuration["Oidc:Authority"]!));

    app.UseHttpsRedirection();
    app.UseBlazorFrameworkFiles();
    app.UseStaticFiles();

    app.UseRouting();
    //app.UseAuthentication();
    //app.UseAuthorization();

    app.UseMiddleware<ExceptionMiddleware>();
    app.UseMiddleware<AccessLogMiddleware>();

    app.MapCarter();

    app.MapFallbackToPage("/_Host");

    if(app.Environment.IsDevelopment())
    {
        var scope = app.Services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<Context>();
        await ctx.MigrateAsync();
    }

    await app.RunAsync();
}
catch(HostAbortedException)
{
    // ignored
}
catch(Exception e)
{
    Log.Logger.Fatal(e, "WebApplication initialization failed!");
}
finally
{
    Log.CloseAndFlush();
}

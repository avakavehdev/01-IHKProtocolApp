using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace Kvno.ProtokollApp.Client.Test.Shared;

public class KvnoLoginTests
{
    public IConfiguration Configuration { get; set; }

    public KvnoLoginTests()
    {
        Configuration = A.Fake<IConfiguration>();
        var section = A.Fake<IConfigurationSection>();

        A.CallTo(() => Configuration[A<string>.Ignored]).Returns("false");
        A.CallTo(() => Configuration.GetSection(A<string>.Ignored)).Returns(section);
        A.CallTo(() => section.Value).Returns("false");
    }

    [Fact]
    public void KvnoLoginShowsUnauthorizedUserName()
    {
        using var ctx = new TestContext();
        ctx.Services.AddSingleton(Configuration);
        var testAuthCtx = ctx.AddTestAuthorization();

        var login = ctx.RenderComponent<KvnoLogin>();
        var userName = login.Find("input").GetAttribute("value");

        Assert.True(userName == "Nicht angemeldet");
    }

    [Fact]
    public void KvnoLoginShowsAuthorizedUserName()
    {
        using var ctx = new TestContext();
        ctx.JSInterop.Setup<string>("getAntiForgeryToken").SetResult("TEST");
        ctx.Services.AddSingleton(Configuration);
        var testAuthCtx = ctx.AddTestAuthorization();

        testAuthCtx.SetAuthorized("Testi, Tester");
        ctx.JSInterop.SetupVoid("timeOutCall", _ => true);

        var login = ctx.RenderComponent<KvnoLogin>();
        var userName = login.Find("input").GetAttribute("value");

        Assert.True(userName == "Testi, Tester");
    }
}

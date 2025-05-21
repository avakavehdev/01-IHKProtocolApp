namespace Kvno.ProtokollApp.Shared.Auth;

public class ClaimValue
{
    public ClaimValue(string type, string value)
        => (Type, Value) = (type, value);

    public string Type { get; set; }

    public string Value { get; set; }
}

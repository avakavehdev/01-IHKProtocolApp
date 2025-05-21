namespace Kvno.ProtokollApp.Shared.Auth;

public record User : UserBase
{
    public static User Anonymous => new();

    public string UserName { get; set; } = "Anonymous";
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;

    public UserRole[] UserRoles { get; set; } = Array.Empty<UserRole>();

    public bool IsAuthenticated { get; set; }
}

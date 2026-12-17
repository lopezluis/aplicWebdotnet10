namespace Comercio.Api.Models;

public sealed class AuthenticatedUser
{
    public long Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
}

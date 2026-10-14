using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Hammerhead.Server.Authentication;

/// <summary>
/// Authentication based on a caller-provided role.
/// Intentionally left simple and insecure to allow for easy user switching.
/// * DEMO ONLY * Not for production use
/// </summary>
public sealed class DemoHeaderAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "DemoHeader";
    public const string RoleHeaderName = "Demo-Permission";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(RoleHeaderName, out var roleHeaders))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        if (roleHeaders.Count != 1)
        {
            return Task.FromResult(AuthenticateResult.Fail(
                $"Send exactly one {RoleHeaderName} header."));
        }

        var role = roleHeaders[0];
        if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(role, "User", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.Fail(
                $"{RoleHeaderName} must be either Admin or User."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, $"Demo {role}"),
            new Claim(ClaimTypes.Role, role!)
        };
        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

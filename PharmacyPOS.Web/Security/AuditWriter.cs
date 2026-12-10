using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PharmacyPOS.Web.Data;
namespace PharmacyPOS.Web.Security;

public sealed record AuditActor(string? UserId, string? UserName, string? IpAddress, string? UserAgent, string? TraceId, string Source)
{
    public static AuditActor From(ClaimsPrincipal principal, HttpContext? http = null, string source = "Web") =>
        new(principal.FindFirstValue(ClaimTypes.NameIdentifier), principal.Identity?.Name,
            http?.Connection.RemoteIpAddress?.ToString(), http?.Request.Headers.UserAgent.ToString(),
            http?.TraceIdentifier, source);
}
public sealed class AuditWriter(IServiceScopeFactory scopes, ILogger<AuditWriter> logger)
{
    private static string? Limit(string? value, int length) =>
        value == null ? null : value.Length <= length ? value : value[..length];

    // Only explicitly allowlisted snapshots; never serialize Identity entities or request bodies.
    public static async Task AppendAsync(DbContext db, AuditActor actor, string category, string module,
        string action, string outcome, string? entityId = null, object? before = null, object? after = null,
        string? detail = null)
    {
        var occurredAt = BangladeshTime.Now;
        var oldJson = before == null ? null : JsonSerializer.Serialize(before);
        var newJson = after == null ? null : JsonSerializer.Serialize(after);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO dbo.AuditEvents
            (OccurredAt, Category, Module, Action, Outcome, ActorUserId, ActorUserName, EntityId,
             OldValues, NewValues, Detail, IpAddress, UserAgent, TraceId, Source)
            VALUES ({occurredAt}, {category}, {module}, {action}, {outcome}, {Limit(actor.UserId,450)},
            {Limit(actor.UserName,256)}, {Limit(entityId,450)}, {oldJson}, {newJson}, {Limit(detail,500)},
            {Limit(actor.IpAddress,64)}, {Limit(actor.UserAgent,512)}, {Limit(actor.TraceId,128)}, {Limit(actor.Source,32)})
            """);
    }

    public async Task SecurityAsync(AuditActor actor, string action, string outcome, string? detail = null)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await AppendAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(),
                actor, "Authentication", "Account", action, outcome, detail: detail);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Security audit persistence failed for {Action}/{Outcome}", action, outcome);
        }
    }
    public async Task ActivityAsync(AuditActor actor, string module, string action,
        string? entityId = null, string? detail = null, string outcome = "Success")
    {
        if (string.IsNullOrEmpty(actor.UserId)) return;
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await AppendAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(),
                actor, "Activity", module, action, outcome, entityId, detail: detail);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Activity audit persistence failed for {Module}/{Action}", module, action);
        }
    }

    public static object UserState(ApplicationUser user, IEnumerable<string> roles) => new
    {
        user.UserName, user.FullName, user.PhoneNumber,
        Roles = roles.OrderBy(x => x).ToArray(),
        Disabled = user.LockoutEnd == DateTimeOffset.MaxValue
    };
}

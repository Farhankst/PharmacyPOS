namespace PharmacyPOS.Web.Security;

// Unmapped EF Core SQL result; schema is managed by the audit migration.
public sealed class AuditEventRow
{
    public long Id { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "datetime")]
    public DateTime OccurredAt { get; set; }
    public string Category { get; set; } = "";
    public string Module { get; set; } = "";
    public string Action { get; set; } = "";
    public string Outcome { get; set; } = "";
    public string? ActorUserId { get; set; }
    public string? ActorUserName { get; set; }
    public string? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? Detail { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? TraceId { get; set; }
    public string Source { get; set; } = "";
}
